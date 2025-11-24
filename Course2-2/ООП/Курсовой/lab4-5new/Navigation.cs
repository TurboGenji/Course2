using lab4_5;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

static public class Navigation
{
    static public Shop Executer; 
    static public Dictionary<Type, Page> Cache = new Dictionary<Type, Page>();
    static public void GoTo(Page page)
    {
        Executer.NavigationTool.Navigate(page);
        Cache.Add(page.GetType(), page);
    }
    static public void GoBack(Page page)
    {
        Cache.Remove(page.GetType());
        Executer.NavigationTool.GoBack();
    }
    static public User User
    {
        get
        {
            return Executer.user;
        }
    }
}
