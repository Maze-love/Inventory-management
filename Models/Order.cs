using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Ims.Models
{
    public class Order
    {
        public int OrderId{get;set;}
        public int ProductId{get;set;}
        
        public virtual Product? Product{get;set;}
        public int UserId{get;set;}
       
        public virtual User? User{get;set;}
        // added
        [Required]
        public decimal ProductAmount{get;set;}
        public DateTime OrderDate{get;set;}= DateTime.Now;
        public OrderStatus Status{get;set;}= OrderStatus.Pending;
    }
    public enum OrderStatus{
        Pending,
        Accepted,
        Rejected
    }
}