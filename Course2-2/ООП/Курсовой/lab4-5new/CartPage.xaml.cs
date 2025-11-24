using lab4_5;
using lab4_5.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

namespace lab4_5new
{
    /// <summary>
    /// Логика взаимодействия для CartPage.xaml
    /// </summary>
    public partial class CartPage : Page
    {
        void GoBack(object sender, RoutedEventArgs e)
        {
            Navigation.GoBack(this);
        }
        public CartPage()
        {
            this.DataContext = UserViewModel.Instance;
            UserViewModel.LoadOrders();
            InitializeComponent();
        }
    }
}
