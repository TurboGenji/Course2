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
using lab4_5.ViewModels;

namespace lab4_5new
{
    /// <summary>
    /// Логика взаимодействия для ReviewsPages.xaml
    /// </summary>
    public partial class ReviewsPages : Page
    {
        public ReviewsPages(Item item)
        {
            this.DataContext = new Reviews(item);
            this.Resources.Add("User", UserViewModel.Instance);
            InitializeComponent();
        }
        private void GoBack(object sender, RoutedEventArgs e)
        {
            Navigation.GoBack(this);
        }
    }
}
