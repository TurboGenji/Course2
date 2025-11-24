using CommunityToolkit.Mvvm.Input;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace lab4_5.ViewModels
{
    public class InvokeCommandWithEventArgs : TriggerAction<DependencyObject>
    {
        public static readonly DependencyProperty CommandProperty =
            DependencyProperty.Register(nameof(Command), typeof(ICommand), typeof(InvokeCommandWithEventArgs));

        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        protected override void Invoke(object parameter)
        {
            if (Command?.CanExecute(parameter) == true)
                Command.Execute(parameter);
        }
    }
    class PhotoValidator : INotifyPropertyChanged
    {
        public Item item { get; set; }
        public ICommand DragEffectsCommand { get; }
        public ICommand DropCommand { get; }

        public PhotoValidator(ref Item image)
        {
            item = image;
            DragEffectsCommand = new RelayCommand<DragEventArgs>(e => DragEffects(e));
            DropCommand = new RelayCommand<DragEventArgs>(e => Drop(e));
        }
        class ExtensionFound : Exception
        {
            public ExtensionFound() : base() { }
        }

        private bool ValideExtension(DragEventArgs e)
        {
            bool isValid = false;
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    string[] file = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (file.Length > 1) throw new Exception();

                    string fileExtension = System.IO.Path.GetExtension(file[0]).ToLower();
                    var allowedExtenstions = new[] { ".jpg", ".png" };
                    foreach (string extenstion in new[] { ".jpg", ".png" })
                        if (fileExtension.Contains(extenstion)) throw new ExtensionFound();
                }
            }
            catch (ExtensionFound)
            {
                isValid = true;
            }
            catch { }
            return isValid;
        }
        private void DragEffects(DragEventArgs e)
        {
            if (ValideExtension(e))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else 
                e.Effects = DragDropEffects.Move;
        }
        private void Drop(DragEventArgs e)
        {
            if (ValideExtension(e))
            {
                string[] file = (string[])e.Data.GetData(DataFormats.FileDrop);
                string nameOfFile = System.IO.Path.GetFileName(file[0]);
                string nameOfFileNoExt = System.IO.Path.GetFileNameWithoutExtension(nameOfFile);
                var savedFiles = Directory.GetFiles("Photos");
                var sameNamed = savedFiles.Select(k => k).Where(k => k.Contains(nameOfFileNoExt)).ToArray();
                if (sameNamed.Length > 0)
                {
                    nameOfFile = $"{nameOfFileNoExt} ({sameNamed.Length}){System.IO.Path.GetExtension(nameOfFile)}";
                }
                File.Copy(file[0], "Photos/" + nameOfFile);
                (Navigation.Cache[typeof(ItemPage)].Resources["Redactor"] as Redactor).Save(item);
                item.PhotoName = nameOfFile;
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
