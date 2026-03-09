using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ims.Data;
using Ims.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ims.Actors
{
    public class Manager
    {
        private readonly ApplicationDbContext _context;
        private Inventory items;
        
        public Manager(ApplicationDbContext context)
        {
            _context= context;
            items= new Inventory(context);
        }
        public List<Product> ViewInventory(){
            var prd= items.ViewItem();
            return prd;
        }
        public List<Category> ViewCategory(){
            var cat= items.ViewCategory();
            return cat;
        }
        public void AddItem(Product product){
             items.AddItem(product);
        }
        public void AddCategory(Category category){
            items.AddCategory(category);
        }
        public void EditProduct(Product product){
            items.EditProduct(product);
        }
        public void EditCategory(Category category){
            items.EditCategory(category);
        }
        public void DeleteProduct(Product product){
            items.DeleteProduct(product);
        }
        public void DeleteCategory(Category category){
            items.DeleteCategory(category);
            
        }
        public  List<Order>SeeOrders(){
            return items.AllOrders();
        }
        
    }
}