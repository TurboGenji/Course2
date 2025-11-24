using System.Windows;
using lab4_5.ViewModels;

namespace lab4_5
{ 
    public partial class Shop : Window
    {
        public User user;
        public Shop(User user)
        {
            InitializeComponent();
            this.user = user;
            UserViewModel.Instance.User = user;
            Navigation.Executer = this;
            Navigation.GoTo(new MainShop());
        }
    }
}
