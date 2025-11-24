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
using System.IO;
using SixLabors.ImageSharp;
using System.Windows.Controls.Ribbon;
using System.Data.Common;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using lab4_5.ViewModels;
using System.Text.RegularExpressions;
using lab4_5new;


namespace lab4_5
{
    /*Планы: 
     * (?) - требует выполнения других вещей для начала
     * (*) - Необязательно
     * (!) - обязательно для курсача
     * (+) - выполнено
     * 1. Добавить кнопку "удаления" для Админа (+)
     * 2. Добавить выбор страны производителя через List (+)
     * 3. Сделать сохранение. (+)
     * 4. Добавление картинки через Drag-Drop (+)
     * 5. Добавить отзывы для Пользователя (!)
     * 6. Добавить удаление отзывов для Админа (?) (!) [5]
     * 7. Сделать кнопку возврата в каталог с иконкой (+)
     */
    public partial class ItemPage : Page
    {
        bool added;
        Item item;
        Item copy;
        
        private void GoBack(object sender, RoutedEventArgs e)
        {
            Navigation.GoBack(this);
        }

        private static readonly Regex _double = new Regex(@"^\d*([.,]\d{0,2})?$");
        private static readonly Regex _int = new Regex(@"^\d+$");

        private void DoubleValidation(object sender, TextChangedEventArgs e)
        {
            if (!_double.IsMatch((sender as TextBox).Text)) ((TextBox)sender).Text = ((Item)this.DataContext).Price.ToString();
        }
        private void IntValidation(object sender, TextChangedEventArgs e)
        {
            if (!_int.IsMatch((sender as TextBox).Text)) ((TextBox)sender).Text = ((Item)this.DataContext).Amount.ToString();
        }
        string[] descs = { "Полное описание", "Короткое описание" };
        private void Swap(object sender, RoutedEventArgs e)
        {
            if (this.FDesc.Visibility == Visibility.Visible)
            {
                this.Description.Content = descs[1];
                this.FDesc.Visibility = Visibility.Collapsed;
                this.SDesc.Visibility = Visibility.Visible;
            }
            else
            {
                this.Description.Content = descs[0];
                this.FDesc.Visibility = Visibility.Visible;
                this.SDesc.Visibility= Visibility.Collapsed;
            }
        }

        void LoadedPage(object sender, RoutedEventArgs e)
        {
            if (Navigation.User.Role == Role.User) this.InputBindings.Clear();
        }

        public ItemPage(Item chosenItem, bool added = false)
        {
            item = chosenItem;
            copy = item.GetCopy();
            this.added = added;
            this.DataContext = copy;
            this.Resources.Add("NumberConverter", new NumberConverter());
            this.Resources.Add("PhotoPathConverter", new PhotoPathConverter());
            this.Resources.Add("isAdmin", new isAdmin());
            this.Resources.Add("User", UserViewModel.Instance);
            this.Resources.Add("VisibilityChanger", new VisibilityChanger());
            this.Resources.Add("NotVisibilityChanger", new VisibilityChangerReversed());
            this.Resources.Add("CountryConverter", new CountryConverter());
            this.Resources.Add("ItemManager", new ItemManager(added ? null : item));
            this.Resources.Add("PhotoValidator", new PhotoValidator(ref copy));
            InitializeComponent();
            if (UserViewModel.Instance.User.Role != Role.User) 
                (this.Resources["Redactor"] as Redactor).Save(item);
            this.Back.Focus();
        }
        void GoToReviews(object sender, RoutedEventArgs e)
        {
            Navigation.GoTo(new ReviewsPages(item));
        }
        
    }
}
