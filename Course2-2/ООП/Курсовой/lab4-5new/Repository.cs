using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab4_5;
using lab4_5.ViewModels;

namespace lab4_5new
{
    class Repository
    {
        public List<Notification> GetNotifications()
        {
            using(var db = new AppDbContext())
                return db.Notification.ToList();
        }
        public List<User> GetUsers()
        {
            using (var db= new AppDbContext())
                return db.Users.ToList();
        }
        public List<Item> GetItems() {
            using (var db = new AppDbContext())
            {
                return db.Items.ToList();
            }
        }
        public void AddItem(Item item)
        {
            using (var db = new AppDbContext())
            {
                db.Items.Add(item);
                db.SaveChanges();
            }
        }
        public void RemoveItem(Item item)
        {
            using (var db = new AppDbContext())
            {
                db.Remove(item);
                db.SaveChanges();
            }
        }
    }


    class UnitOfWork
    {
        public Repository repository;
        UnitOfWork()
        {
            repository = new Repository();
        }
    }
}
