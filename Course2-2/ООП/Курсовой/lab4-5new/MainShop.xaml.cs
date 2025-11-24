using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using System.Linq;
using System.Security.Cryptography;
using System.Reflection;
using lab4_5.ViewModels;
using lab4_5new;

namespace lab4_5
{
    /* Планы:
     * 1. Добавить функцию "Добавить" для админа (+)
     * 2. Сделать сортировку по цене (с выбором "Asc" или "Desc")
     * 3. Сделать сортировку по количеству товара (с фильтрацией)
     * 4. Добавить корзину для Пользователя
     */
    public partial class MainShop : Page
    {
        ResourceDictionary rus;
        ResourceDictionary eng;
        bool isRus = true;
        public MainShop()
        {
            rus = new ResourceDictionary();
            rus.Source = new Uri("Langs/rus.xaml", UriKind.Relative);
            eng = new ResourceDictionary();
            eng.Source = new Uri("Langs/eng.xaml", UriKind.Relative);
            Resources.Add("PhotoPathConverter", new lab4_5.ViewModels.PhotoPathConverter());
            Resources.Add("VisibilityChanger", new VisibilityChanger());
            Resources.Add("User", lab4_5.ViewModels.UserViewModel.Instance);
            Resources.Add("ItemManagment", new ItemManager());
            InitializeComponent();
        }
        void GoToCart(object sender, RoutedEventArgs e)
        {
            Navigation.GoTo(new CartPage());
        }
        public void LogOut(object sender, RoutedEventArgs e)
        {
            Navigation.Executer.Close();
        }
        void SwapLangs(object sender, RoutedEventArgs e)
        {
            if (!isRus)
            {
                try
                {
                    Application.Current.Resources.MergedDictionaries.Remove(eng);
                    Application.Current.Resources.MergedDictionaries.Add(rus);
                }
                catch { }

            }
            else
            {
                try
                {
                    Application.Current.Resources.MergedDictionaries.Remove(rus);
                    Application.Current.Resources.MergedDictionaries.Add(eng);
                }
                catch { }
            }
            isRus = !isRus;
        }
    }
}
