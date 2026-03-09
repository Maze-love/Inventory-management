using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Ims.Models
{
    public class Product
    {
        public int ProductId{get;set;}
        [Required]
        public string Name{get;set;}
        
        public int Price{get;set;}
        [Required]
        public int Amount { get; set; }
        public int CategoryId{get;set;}
        [ForeignKey("CategoryId")]
        public virtual Category? Category{get;set;}
        public virtual ICollection<Order>? Orders{get;set;}
    }
}