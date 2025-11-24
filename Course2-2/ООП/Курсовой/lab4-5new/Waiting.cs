using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4_5.ViewModels
{
    public class Waiting
    {
        [Key]
        public int Id { get; set; }
        public int OrderId {  get; set; }
        public DateTime WaitedFrom { get; set; }
        public Waiting() { }   
        public Waiting(Order order) {
            if (Exists(order)) throw new Exception();            
            Id = SetId(); OrderId = order.Id; WaitedFrom = DateTime.Now; }
        bool Exists(Order order)
        {
            using (var context = new AppDbContext())
            {
                var waiters = context.Waiting.ToArray();
                foreach (var waiter in waiters) 
                    if (waiter.OrderId == order.Id) return true;
            }
            return false;
        }
        private int SetId()
        {
            using (var context = new AppDbContext())
            {
                int id = 1;
                var Ids = context.Waiting.Select(x => x.Id);
                foreach (var ds in Ids)
                    if (ds == id) id++;
                    else id++;
                return id;
            } 

        }
    }
}
