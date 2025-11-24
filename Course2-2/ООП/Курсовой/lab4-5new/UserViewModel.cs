using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;


namespace lab4_5.ViewModels
{
    public class Order : INotifyPropertyChanged
    {
        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand RequestCommand { get; }
        [Key]
        public int Id { get; set; }
        private string _user;
        public string Orderer { get { return _user; }
            set
            {
                _user = value;
                OnPropertyChanged("Id");
            } 
        }
        private string _item;
        public string Item
        {
            get { return _item; }
            set { 
                _item = value;
                OnPropertyChanged("Item");
            }
        }
        private int _amount;
        public int Amount { get { return _amount; } set
            {
                _amount = value;
                using (var context = new AppDbContext())
                {
                    if (Amount == 0)
                    {
                        var Waiters = context.Waiting.ToArray();
                        foreach (var waiter in Waiters) 
                            if (waiter.OrderId == this.Id)
                            {
                                context.Waiting.Remove(waiter);
                                context.SaveChanges();
                                break;
                            }
                        context.Orders.Remove(this);
                        context.SaveChanges();
                        UserViewModel.LoadOrders();
                        return;
                    }
                    Item item = context.Items.Find(Item);
                    Handled = item.Amount >= Amount;
                }
                try
                {
                    UserViewModel.SaveChanges();
                }
                catch { }
                OnPropertyChanged("Amount");
                OnPropertyChanged("GetSum");
            }
        }
        private bool _handled;
        public bool Handled
        {
            get { return _handled; }
            set
            {
                _handled = value;
                OnPropertyChanged("Handled");
            }
        }
        public ICollection<Waiting> Waitings { get; set; }
        public Order(Item item)
        {
            Orderer = UserViewModel._user.Name;
            Item = item.Name;
            Amount = 1;
            SetId();
            IncreaseQuantityCommand = new RelayCommand(() => Amount = Amount + 1);
            DecreaseQuantityCommand = new RelayCommand(() => Amount = Amount - 1);
            ClearCommand = new RelayCommand(() => Amount = 0);
            RequestCommand = new RelayCommand(Request);
        }
        public Order()
        {
            IncreaseQuantityCommand = new RelayCommand(() => Amount = Amount + 1);
            DecreaseQuantityCommand = new RelayCommand(() => Amount = Amount - 1);
            ClearCommand = new RelayCommand(() => Amount = 0);
            RequestCommand = new RelayCommand(Request);
        }
        public void DeleteWaiterStatus()
        {
            using (var context = new AppDbContext())
            {
                var Waiters = context.Waiting.Where(k => k.OrderId == this.Id).ToArray();

                context.Waiting.Remove(Waiters[0]);
                context.SaveChanges();
                Notification notification = new Notification(this.Orderer, $"Ваш товар \"{this.Item}\" появился в наличии");
                context.Notification.Add(notification);
                context.SaveChanges();
            }
        }
        
        public static List<Order> UnhandledOrders(Item item)
        {
            List<Order> result = new List<Order>();
            using (var context = new AppDbContext())
            {
                var Waiters = context.Waiting.OrderBy(k=>k.WaitedFrom).ToList();
                var AllOrders = context.Orders.ToList();
                foreach (var waiter in Waiters)
                    foreach (var order in AllOrders.Where(k=>k.Item == item.Name))
                    {
                        if (waiter.OrderId == order.Id) result.Add(order);
                    }
                return result;
            }
        }
        public void Request()
        {
            using (var context = new AppDbContext())
            {
                this.Amount = this.Amount;
                if (Handled)
                {
                    var items = context.Items.ToArray();
                    foreach (var item in items)
                        if (item.Name == this.Item)
                        {
                            Notification.CreateNotification($"Товар {this.Item} был успешно вам отправлен");
                            context.Items.Update(item);
                            item.Amount -= this.Amount;
                            context.SaveChanges();
                            break;
                        }
                    
                    Amount = 0;
                }
                else
                {
                    try
                    {
                        Waiting waiter = new Waiting(this);
                        context.Waiting.Add(waiter);
                        context.SaveChanges();
                    }
                    catch { }
                    MessageBox.Show("Мы уведомим вас при поступлении товара");
                }
                UserViewModel.Instance.OnPropertyChanged("User");
            }
        }
        public Order GetClone()
        {
            return new Order
            {
                Id = Id,
                Item = Item,
                Orderer = Orderer,
                Amount = Amount,
            };
        }
        public void SetId()
        {
            int id = 1;
            int[] arrayofIds;
            using (var context = new AppDbContext())
            {
                arrayofIds = context.Orders.Select(k => k.Id).ToArray();
            }
            foreach (var Id in arrayofIds)
                if (Id == id)
                    id++;
                else
                    break;
            this.Id = id;
        }
        public double GetSum
        {
            get
            {
                using (var context = new AppDbContext())
                {
                    Item? item = context.Items.Find(_item);
                    if (item == null) throw new Exception();
                    return Math.Round(item.Price * Amount, 2);
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    public class UserViewModel : INotifyPropertyChanged
    {
        private static UserViewModel _instance = new UserViewModel();
        public static UserViewModel Instance => _instance;
        public static ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        private static List<Order> _orders = new List<Order>();
        public static ObservableCollection<User> Users { get; } = new ObservableCollection<User>();
        public static ObservableCollection<Notification> Notifications { get; } = new ObservableCollection<Notification>();
        public ICommand DeleteOrdersCommand { get; }
        public ICommand ClearNotificationsCommand {  get; }
        public ICommand RequestAllOrdersCommand { get; }

        public static User _user;
        public User User
        {
            get => _user;
            set
            {
                if (_user != value)
                {
                    _user = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private UserViewModel() {
            DeleteOrdersCommand = new RelayCommand(() =>
            {
                for (int i = 0; i < Orders.Count;)
                    Orders[0].Amount = 0;
                LoadOrders();
            });
            ClearNotificationsCommand = new RelayCommand(() =>
            {
                using (var context = new AppDbContext())
                {
                    context.Notification.RemoveRange(Notifications);
                    context.SaveChanges();
                    LoadNotifications();
                    OnPropertyChanged("User");
                }
            });
            RequestAllOrdersCommand = new RelayCommand(RequestAllOrders);
        }
        public static void LoadOrders()
        {
            Orders.Clear();
            _orders.Clear();
            using (var context = new AppDbContext())
            {
                var orders = context.Orders.ToArray();
                foreach (var order in orders.Where(k => k.Orderer == Instance.User.Name))
                {
                    Orders.Add(order);
                }
            }
            _orders.AddRange(Orders.Select(k=>k.GetClone()));
        }
        public static void RequestAllOrders()
        {
            int orderscount = Orders.Count;
            for (int i = 0; i < Orders.Count;)
            {
                Orders[i].Request();
                if (Orders.Count == orderscount) i++;
            }
        }
        public static void LoadUsers()
        {
            Users.Clear();
            using (var context = new AppDbContext())
            {
                foreach(var user in context.Users)
                    Users.Add(user);
            }
        }

        public static void LoadNotifications()
        {
            Notifications.Clear();
            using (var context = new AppDbContext())
            {
                var orders = context.Notification.ToArray();
                foreach (var notif in orders.Where(k => k.Username == Instance.User.Name))
                {
                    Notifications.Add(notif);
                }
            }
        }
        public static void SaveChanges()
        {
            using (var context = new AppDbContext())
            {
                context.Orders.RemoveRange(_orders);
                context.Orders.AddRange(Orders);
                context.SaveChanges();
            }
        }
    }
}
