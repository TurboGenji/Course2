using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using lab4_5.ViewModels;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.Input;
using System.Linq.Expressions;
using SixLabors.ImageSharp.Formats;
using System.Net.Mime;

namespace lab4_5
{
    public class ItemManager : INotifyPropertyChanged
    {
        private Item? Item { get; set; }
        public ICommand OpenItemCommand { get; }
        public ICommand CopyItemCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand PasteItemCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand CreateItemCommand { get; }
        public ICommand PasteRedactedCommand { get; }
        public ItemManager(Item? item = null)
        {
            Item = item;
            OpenItemCommand = new RelayCommand<Item>(item => OpenItem(item));
            CopyItemCommand = new RelayCommand<Item>(item => CopyItem(item));
            PasteItemCommand = new RelayCommand<Item>(item => PasteItem(item));
            DeleteItemCommand = new RelayCommand<Item>(item => DeleteItem(item));
            CreateItemCommand = new RelayCommand(CreateItem);
            PasteRedactedCommand = new RelayCommand<Item>(item=>PasteRedacted(item));
            AddToCartCommand = new RelayCommand<Item>(item =>  AddToCart(item));
        }
        public static void OpenItem(Item item)
        {
            Navigation.GoTo(new ItemPage(item));
        }
        private void CopyItem(Item item)
        {
            Clipboard.SetText(JsonSerializer.Serialize(item));
        }
        private void PasteItem(Item item)
        {
            try
            {
                var taken = JsonSerializer.Deserialize<Item>(Clipboard.GetText());
                using (var context = new AppDbContext())
                {
                    Item[] same = context.Items.Select(x => x).Where(x => x.Name == item.Name).ToArray();
                    taken.Name = taken.Name + $" ({same.Length})";
                    try
                    {
                        var c = Navigation.Cache[typeof(ItemPage)]; item.Equals(taken);
                    }
                    catch
                    {
                        Item? found = context.Items.Find(item.Name);
                        if (found == null) throw new Exception();
                        context.Items.Remove(found);
                        context.Items.Add(taken);
                        context.SaveChanges();
                    }
                    lab4_5.ViewModels.ItemsViewModel.LoadItems();
                }
            }
            catch
            {
                MessageBox.Show("Unable to Paste an Item");
            }
        }
        private async void PasteRedacted(Item item)
        {
            try
            {
                using (var context = new AppDbContext())
                    using (var trans = await context.Database.BeginTransactionAsync())
                {
                    Item? found;
                    if (Item != null)
                    {
                        found = context.Items.Find(this.Item.Name);
                        if (found == null) throw new Exception();
                        List<Order> unhandledOrders = Order.UnhandledOrders(found);
                        foreach (var order in unhandledOrders)
                        {
                            if (order.Amount <= item.Amount)
                                order.DeleteWaiterStatus();
                        }
                        if (item.Name != found.Name)
                        {
                            List<Order> orders = context.Orders.Where(k=>k.Item == found.Name).ToList();
                            if (orders.Count > 0) throw new Exception("Невозможно изменить имя товара, пока есть на него заказы.");
                            List<Reply> replies = context.Reviews.Where(k=>  k.Item == found.Name).ToList();
                            if (replies.Count > 0) throw new Exception("Невозможно изменить имя товара, пока есть комментарии.");
                        }
                        context.Items.Remove(found);
                    }
                    context.Items.Add(item);
                    context.SaveChanges();
                    await trans.CommitAsync();
                    Item = item;
                    lab4_5.ViewModels.ItemsViewModel.LoadItems();
                    MessageBox.Show("Успешно сохранено");
                }
            }
            catch(Exception e)
            {
                MessageBox.Show(e.Message);
            }
            catch {
                MessageBox.Show("Unable to Save\n" +
                    "Possible reasons: Name of item repeats.");
            }

        }

        private void DeleteItem(Item? item)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    List<Reply> replies = new();
                    if (item != null)
                    {
                        replies = context.Reviews.Where((k) => k.Item == item.Name).ToList();
                        context.Reviews.RemoveRange(replies);
                        context.SaveChanges();
                        context.Items.Remove(item);
                    }
                    else
                        if (Item != null)
                    {
                        replies = context.Reviews.Where((k) => k.Item == Item.Name).ToList();
                        context.Reviews.RemoveRange(replies);
                        context.SaveChanges();
                        context.Items.Remove(Item);
                    }
                    context.SaveChanges();
                }
                lab4_5.ViewModels.ItemsViewModel.LoadItems();
            }
            catch
            {
                MessageBox.Show("Не удалось удалить товар");
            }
        }
        private void CreateItem()
        {
            Navigation.GoTo(new ItemPage(new Item(), true));
        }

        private void AddToCart(Item item)
        {
            using (var context = new AppDbContext())
            {
                Order[] orders = context.Orders.ToArray();
                Order? order = null;
                foreach (var orderItem in orders)
                    if (orderItem.Item == item.Name)
                    {
                        order = orderItem;
                        break;
                    }
                if (order == null)
                {
                    order = new Order(item);
                    context.Orders.Add(order);
                }
                else
                {
                    order.Amount += 1;
                }
                context.SaveChanges();

            }
        }

        public ItemManager()
        {
            Item = null;
            OpenItemCommand = new RelayCommand<Item>(item => OpenItem(item));
            CopyItemCommand = new RelayCommand<Item>(item => CopyItem(item));
            PasteItemCommand = new RelayCommand<Item>(item => PasteItem(item));
            DeleteItemCommand = new RelayCommand<Item>(item => DeleteItem(item));
            CreateItemCommand = new RelayCommand(CreateItem);
            PasteRedactedCommand = new RelayCommand<Item>(item => PasteRedacted(item));
            AddToCartCommand = new RelayCommand<Item>(item => AddToCart(item));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    }
}
