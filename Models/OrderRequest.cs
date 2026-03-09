using Ims.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace Ims;

public class OrderRequest
{
        public int CustomerId{get;set;}
        public DateTime OrderDate{get;set;}= DateTime.Now;
        public Product Product{get;set;}= new Product();
        [Required]
        [Range(1,int.MaxValue,ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity{get;set;}
    
}
