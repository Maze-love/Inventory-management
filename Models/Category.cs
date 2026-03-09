using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Ims.Models
{
    public class Category
    {
        public int CategoryId{get;set;}
        [Required]
        public string CategoryName{get;set;}
        public virtual ICollection<Product>? Products{get;set;}
    }
}