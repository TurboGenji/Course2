using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using System.Windows;
using System.Text.Json;
using System.Runtime.CompilerServices;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Globalization;
using System.IO;
using Microsoft.Xaml.Behaviors.Core;
namespace lab4_5.ViewModels
{
    public class Filters
    {
        public interface IFilter
        {
            string Name { get; set; }
            bool IsChecked { get; set; }
            void Action();
        }
        public class Filter<T> : INotifyPropertyChanged, IFilter
        {
            public event PropertyChangedEventHandler? PropertyChanged;

            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
            {
                if (EqualityComparer<T>.Default.Equals(field, value)) return false;
                field = value;
                OnPropertyChanged(propertyName);
                return true;
            }
            string _name;
            public string Name
            {
                get
                {
                    return _name;
                }
                set
                {
                    SetField(ref _name, value);
                }
            }
            public Action<T> howToCheck;
            T _value;
            public T Value
            {
                get
                {
                    return _value;
                }
                set
                {
                    SetField(ref _value, value);
                    if (IsChecked)
                        howToCheck(value);
                }
            }
            bool _isChecked;
            public bool IsChecked
            {
                get { return _isChecked; }
                set
                {
                    SetField(ref _isChecked, value);
                    if (IsChecked)
                        howToCheck(Value);
                    else
                        RestoreFiltering();
                }
            }
            public Filter(string name, T value, Action<T> HowToCheck, bool isChecked = false)
            {
                Name = name;
                Value = value;
                howToCheck = HowToCheck;
                _isChecked = isChecked;
            }
            public void Action() => howToCheck(Value);
        }
        public static Filter<Double> MaxPrice { get; private set; } 
        public static Filter<Double> MinPrice { get; private set; } 
        public static Filter<string> Search { get; private set; } 
        public static Filter<Sorter> AscendDescend { get; private set; }
        static Dictionary<string, IFilter> GetActiveFilters()
        {
            Dictionary<string, IFilter> filters = new Dictionary<string, IFilter>();
            if (MaxPrice.IsChecked) filters.Add(MaxPrice.Name, MaxPrice);
            if (MinPrice.IsChecked) filters.Add(MinPrice.Name, MinPrice);
            filters.Add(Search.Name, Search);
            if (AscendDescend.IsChecked) filters.Add(AscendDescend.Name, AscendDescend);


            return filters;
        }
        static public bool Restoring = false;
        static void RestoreFiltering(IFilter exclude = null)
        {
            if (Restoring) return;
            Restoring = true;
            ItemsViewModel.LoadItems();
            var filters = GetActiveFilters();
            foreach (var item in filters)
            {
                if (item.Value.IsChecked && item.Value != exclude)
                    item.Value.Action();
            }
            Restoring = false;
        }
        public enum AscDesc { None = 0, Asc, Desc };
        public static string[] Properties { get; } = { "Цена", "Количество" };
        public static string[] AscDescStrings { get; } = { "Никак", "Возрастанию", "Убыванию" };
        public class Sorter : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler? PropertyChanged;
            
            protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }

            protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
            {
                if (EqualityComparer<T>.Default.Equals(field, value)) return false;
                field = value;
                OnPropertyChanged(propertyName);
                return true;
            }
            public IFilter parent;
            private AscDesc _sort;
            public AscDesc Sort
            {
                get
                {
                    return _sort;
                }
                set
                {
                    SetField(ref _sort, value);
                    try
                    {
                        if (parent.IsChecked)
                            parent.Action();
                    }
                    catch { }
                }
            }
            public string _propertyName;
            public string PropertyName
            {
                get { return _propertyName; }
                set
                {
                    SetField(ref _propertyName, value);
                }
            }
            public Sorter(AscDesc ascDesc, string propertyName)
            {
                this._sort = ascDesc;
                this.PropertyName = propertyName;
            }
        }      

        public Filters()
        {
            MaxPrice = new Filter<double>("Макс. Цена", 0, (double max) =>
            {
                if (!Restoring)
                    RestoreFiltering(MaxPrice);
                var items = ItemsViewModel.Items.Where(k => k.Price <= max).ToList();
                ItemsViewModel.Items.Clear();
                foreach (var item in items)
                    ItemsViewModel.Items.Add(item);
            });
            MinPrice = new Filter<double>("Мин. Цена", 0, (double min) =>
            {
                if (!Restoring)
                    RestoreFiltering(MinPrice);
                var items = ItemsViewModel.Items.Where(k => k.Price >= min).ToList();
                ItemsViewModel.Items.Clear();
                foreach (var item in items)
                    ItemsViewModel.Items.Add(item);
            });
            Search = new Filter<string>("Search", string.Empty, (string search) =>
            {
                if (!Restoring)
                    RestoreFiltering(Search);
                if (search == string.Empty)
                {
                    return;
                }
                var items = ItemsViewModel.Items.Where(k => k.Name.Contains(search)).ToList();
                ItemsViewModel.Items.Clear();
                foreach (var item in items)
                    ItemsViewModel.Items.Add(item);
            }, true);
            AscendDescend = new Filter<Sorter>("Сортировать по", new Sorter(AscDesc.None, string.Empty), (Sorter filter) =>
            {
                if (!Restoring)
                    RestoreFiltering(AscendDescend);
                if (filter.Sort == AscDesc.None)
                    return;
                if (filter.PropertyName == "Цена")
                {
                    List<Item> items;
                    if (filter.Sort == AscDesc.Asc)
                    {
                        items = ItemsViewModel.Items.OrderBy(k => k.Price).ToList();
                    }
                    else
                        items = ItemsViewModel.Items.OrderByDescending(k => k.Price).ToList();
                    ItemsViewModel.Items.Clear();
                    foreach (var item in items)
                        ItemsViewModel.Items.Add(item);
                }
                if (filter.PropertyName == "Количесвто")
                {
                    List<Item> items;
                    if (filter.Sort == AscDesc.Asc)
                        items = ItemsViewModel.Items.OrderBy(k => k.Amount).ToList();
                    else
                        items = ItemsViewModel.Items.OrderByDescending(k => k.Amount).ToList();
                    ItemsViewModel.Items.Clear();
                    foreach (var item in items)
                        ItemsViewModel.Items.Add(item);
                }
            });
            AscendDescend.Value.parent = AscendDescend;
        }

    }
    public class ItemsViewModel : INotifyPropertyChanged
    {
        
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        static public Filters Filtering {get; set;}
        static public ObservableCollection<Item> Items { get; } = new ObservableCollection<Item>();
        public User User { get; set; }
        public ICommand OpenItemCommand { get; }
        public ItemsViewModel()
        {
            LoadItems();
            this.User = Navigation.Executer.user;
            Filtering = new Filters();
            OpenItemCommand = new RelayCommand<Item>(item => lab4_5.ItemManager.OpenItem(item));
        }
        
        public static void LoadItems()
        {
            Items.Clear();
            using (var context = new AppDbContext())
            {
                foreach (var item in context.Items)
                {
                    if (item.Available && UserViewModel.Instance.User.Role == Role.User)
                        Items.Add(item);
                    else if (UserViewModel.Instance.User.Role == Role.Admin)
                        Items.Add(item);
                }
            }
        }
        
    }
}
