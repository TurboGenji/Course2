using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.IO;
using System.Windows.Shapes;
using System.Windows;
using System.Windows.Controls;


namespace lab4_5.ViewModels
{
    public class PhotoPathConverter : IValueConverter
    {
        public static (int Width, int Height) GetImageDimensions(string imagePath)
        {
            using (SixLabors.ImageSharp.Image image = SixLabors.ImageSharp.Image.Load(imagePath))
            {
                return (image.Width, image.Height);
            }
        }
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string? PhotoName = value as string;
            string path;
            if (PhotoName == null)
                path = "Photos/default/base.jpg";
            else
                path = File.Exists("Photos/" + PhotoName) ? $"Photos/{PhotoName}" : "Photos/default/base.jpg";
            var image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Relative);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            if (parameter != null)
            {
                var dif = GetImageDimensions(path);
                var size = dif.Width < dif.Height ? dif.Width : dif.Height;
                var crop = new CroppedBitmap(image, new Int32Rect(0, 0, size, size));
                crop.Freeze();
                return crop;
            }
            image.Freeze();
            return image;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class NumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int num)
                return num.ToString();

            if (value is double d)
                return d.ToString();
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var numb = targetType == typeof(double) ? System.Convert.ToDouble(value) : System.Convert.ToInt32(value);
            return numb;
        }
    }
    public class isAdmin : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is User user && user.Role == Role.Admin;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class VisibilityChangerReversed : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is User user && user.Role == Role.User ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class VisibilityChanger : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is User user && user.Role == Role.Admin ? Visibility.Visible : Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class CountryConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Item.COUNTRY)
            {
                try
                {
                    return Item.Countries[(int)value];
                }
                catch
                {
                    return "Not selected";
                }
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Item.ReturnIndex(value as string);
        }
    }
    public class ItemFinder : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var item = value as string;
            using (var context = new AppDbContext())
            {
                Item resulting = context.Items.Find(item);
                return resulting;
            }
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class FilterConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string str)
                return str;
            if (value is int numb)
                return numb.ToString();
            if (value is double doub)
                return doub.ToString();
            if (value is Filters.AscDesc ascdesc)
            {
                string[] strings = { "Никак", "Возрастанию", "Убыванию" };
                return strings[(int)ascdesc];
            }
            if (value is bool really)
                return really;
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (targetType == typeof(string))
                return value as string;
            if (targetType == typeof(int))
                return System.Convert.ToInt32(value);
            if (targetType == typeof(double))
                try
                {
                    return System.Convert.ToDouble(value);
                }
                catch { return 0; }
            if (targetType == typeof(Filters.AscDesc))
            {
                string[] strings = { "Никак", "Возрастанию", "Убыванию" };
                for (int i = 0; i < strings.Length; i++)
                    if (strings[i] == value as string) return (Filters.AscDesc)i;
            }
            if (targetType == typeof(bool))
                return (bool)value;
            MessageBox.Show($"{value.GetType()}");
            throw new NotImplementedException();
        }
    }
    public class DateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime date)
            {
                var minutes = date.Minute <= 0? "0" + date.Minute.ToString(): date.Minute.ToString();
                return $"{date.Year}.{date.Month}.{date.Day} {date.Hour}:{minutes}";
            }
            return string.Empty;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class ExistsReply : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int id && UserViewModel.Instance.User.Role == Role.Admin)
            {
                using (var context = new AppDbContext())
                {
                    foreach (var item in context.Reviews)
                        if (item.ParentReviewId == id) return Visibility.Collapsed;
                    return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class ExistsReplyReversed : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int id)
            {
                using (var context = new AppDbContext())
                {
                    foreach (var item in context.Reviews)
                        if (item.ParentReviewId == id)
                            return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class CreatedReply : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string item)
            {
                using (var context = new AppDbContext())
                {
                    foreach (var review in context.Reviews.Where(k => k.Item == item))
                        if (review.Username == UserViewModel.Instance.User.Name)
                            return Visibility.Collapsed;
                }
                if (UserViewModel.Instance.User.Role == Role.Admin) return Visibility.Collapsed;
                return Visibility.Visible;
            }
            return Visibility.Collapsed;
        }

            
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class ReplyFactoryConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is int id)
            {
                using (var context = new AppDbContext())
                {
                    foreach (var item in context.Reviews)
                        if (item.ParentReviewId == id) return item;
                }
                return new Reply(id);
            }
            if (values[0] is Item Item)
            {
                return new Reply(Item);
            }
            throw new NotImplementedException();
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    public class HasNotifications : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is User user)
            {
                UserViewModel.LoadNotifications();
                if (user.Role == Role.Admin) return Visibility.Collapsed;
                if (UserViewModel.Notifications.Count > 0) return Visibility.Visible;
                return Visibility.Collapsed;
            }
            throw new NotImplementedException();
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
