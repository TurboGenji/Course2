using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace lab4_5
{
    using System.Windows.Input;

    public static class LoginCommands
    {
        public static readonly RoutedUICommand SignIn = new RoutedUICommand(
            "Войти",                 // UI текст
            "SignIn",                // Имя команды
            typeof(LoginCommands),   // Владелец
            new InputGestureCollection() { new KeyGesture(Key.F5) } // Горячая клавиша
        );
    }

    public partial class MainWindow : Window
    {
        public static readonly RoutedEvent LoginDirectEvent = EventManager.RegisterRoutedEvent(
    "LoginDirect", RoutingStrategy.Direct, typeof(RoutedEventHandler), typeof(MainWindow));

        private void OnLoginDirect(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("LoginDirect: Обработано только в источнике");
        }
        private void LoginPanel_Tunnel(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("LoginPanel: Туннелирующее событие (PreviewLogin)");
        }

        private void LoginPanel_Bubble(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine("LoginPanel: Всплывающее событие (LoginBubble)");
        }
        public MainWindow()
        {
            InitializeComponent();
            if (Debugger.IsAttached)
            {
                this.LoginBox.Text = "admin";
                this.PasswordBox.Password = "2Ale0X0e0Y6";
            }
            AddHandler(LoginDirectEvent, new RoutedEventHandler(OnLoginDirect));
            CommandBindings.Add(new CommandBinding(LoginCommands.SignIn, SignInAccaunt, CanExecuteSignIn));
        }
        private void ShowLoginPanel(object sender, RoutedEventArgs e)
        {
            this.LoginPanel.Visibility = Visibility.Visible;
            HideButtons();
        }
        private void SignInAccaunt(Object sender, RoutedEventArgs e)
        {
            RaiseEvent(new RoutedEventArgs(LoginDirectEvent));
            RaiseEvent(new RoutedEventArgs(LoginEvents.PreviewLoginEvent));
            RaiseEvent(new RoutedEventArgs(LoginEvents.LoginBubbleEvent));
            this.LoginPanel.Visibility = Visibility.Collapsed;
            using (var context = new AppDbContext()) {
                foreach (User Name in context.Users)
                {
                    if (this.LoginBox.Text == Name.Name && this.PasswordBox.Password == Name.Password)
                    {
                        CallProgram(Name);
                        break;
                    }
                }
                this.PasswordBox.Password = string.Empty;
                this.LoginBox.Text = string.Empty;
            }
            this.Close();
        }
        private void CallProgram(User Name)
        {
            Shop s = new Shop(Name);
            s.Show();
        }
        
        private void Register(object sender, RoutedEventArgs e)
        {
            using (var context = new AppDbContext()) {
                foreach (User Name in context.Users)
                {
                    if (Name.Password == this.RegisterPassword.Password || Name.Name == this.RegisterName.Text) return;
                }
            }
            if (this.RegisterPassword.Password.Length < 8) return;
            User NEW = new User(RegisterName.Text, RegisterPassword.Password.ToString());
            using (var context = new AppDbContext())
            {
                context.Users.Add(NEW);
                context.SaveChanges();
            }
            CallProgram(NEW);
        }
        
        private void Registrate(object sender, RoutedEventArgs e)
        {
            this.RegisterPanel.Visibility = Visibility.Visible;
            HideButtons();
        }
        private void HideButtons()
        {
            this.LoginButton.Visibility = Visibility.Collapsed;
            this.RegisterButton.Visibility = Visibility.Collapsed;
        }
        private void CanExecuteSignIn(object sender, CanExecuteRoutedEventArgs e)
        {
            // Можно выполнять команду, если логин и пароль не пустые
            e.CanExecute = !string.IsNullOrWhiteSpace(LoginBox.Text) &&
                           !string.IsNullOrWhiteSpace(PasswordBox.Password);
        }
    }
}
