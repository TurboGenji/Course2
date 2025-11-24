using Azure.Core;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Xaml.Behaviors.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;

namespace lab4_5
{
    public class Redactor
    {
        List<Item> history = new List<Item>();
        int index = 0;
        bool Redacted = false;
        public ICommand RedoCommand { get; set; }
        public ICommand UndoCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public Redactor() {
            RedoCommand = new RelayCommand(Redo);
            UndoCommand = new RelayCommand(Undo);
            SaveCommand = new RelayCommand<Item>(item => Save(item));
        }
        public void Redo()
        {
            try
            {
                Page page = Navigation.Cache[typeof(ItemPage)];
                if (index == history.Count - 1) throw new Exception();
                Redacted = true;
                page.DataContext = history[++index];
            }
            catch {
                
            }
        }
        public void Undo()
        {
            try
            {
                Page page = Navigation.Cache[typeof(ItemPage)];
                if (index == -1) throw new Exception();
                Redacted = true;
                page.DataContext = history[--index];
            }
            catch { }
        }

        public void Save(Item item)
        {
            if (Redacted)
            {
                Redacted = !Redacted;
                return;
            }
            if (index < history.Count - 1)
                history[index++] = item;
            else
            {
                history.Add(item);
                index = history.Count - 1;
            }
        }
    }
}
