using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using lab4_5.ViewModels;


namespace lab4_5
{ 
    public enum Role { User, Admin };

    public class User
    {
        public Role Role { get; set; } = Role.User;
        [Key]
        public string Name { get; set; }
        public string Password { get; set; }
        public ICollection<Order> Orders { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        public User()
        {
            Role = Role.User;
            Name = string.Empty;
            Password = string.Empty;
        }
        public User(string login, string password, Role role = Role.User)
        {
            this.Role = role;
            this.Name = login;
            this.Password = password;
        }
    }
}
