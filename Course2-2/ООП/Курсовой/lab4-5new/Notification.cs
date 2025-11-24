using Azure.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_5.ViewModels
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Text { get; set; }
        public Notification() { }
        public Notification(string user, string text)
        {
            Id = SetId();
            Username = user;
            Text = text;
        }
        private int SetId()
        {
            using (var context = new AppDbContext())
            {
                int id = 1;
                var Ids = context.Notification.Select(x => x.Id);
                foreach (var ds in Ids)
                    if (ds == id) id++;
                    else id++;
                return id;
            }

        }
        static public void CreateNotification(string message)
        {
            var note = new Notification(UserViewModel.Instance.User.Name, message);
            using (var context = new AppDbContext())
            {
                context.Notification.Add(note);
                context.SaveChanges();
            }
            UserViewModel.LoadNotifications();
        }
    }
}
