using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ims.Data;
using Ims.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Ims.Actors
{
    public class Inventory
    {
        private readonly ApplicationDbContext _context;
        
        public Inventory(ApplicationDbContext context)
        {
             _context= context;   
        }
        public List<Product> ViewItem(){
            var prd= _context.Product.Include(p=>p.Category).ToList();
            return prd;
        }
        public List<Category> ViewCategory(){
            var cat= _context.Category.ToList();
            return cat;
        }
        public void AddItem(Product product){
                _context.Product.Add(product);
                _context.SaveChanges();
        }
        public void AddCategory(Category category){
             _context.Category.Add(category);
             _context.SaveChanges();
        }
    
        public void EditProduct(Product prod){
            _context.Product.Update(prod);
            _context.SaveChanges();
        }
        public void EditCategory(Category category){
            _context.Category.Update(category);
            _context.SaveChanges();
        }
        public void DeleteProduct(Product product){
                _context.Product.Remove(product);
                _context.SaveChanges();
        
        }
        public void DeleteCategory(Category category){
                _context.Category.Remove(category);
                _context.SaveChanges();
        }
        public Category GetCategory(int? id){
            Category cat=_context.Category.Find(id);
            return cat;  
        }
        public Product GetProduct(int ?id){
            return _context.Product.Find(id);
        }
        public bool CheckCategoryAvailability(int? id){
            var categoryFind= _context.Category.Find(id);
            if (categoryFind !=null){return true;}
            else return false;
        }
        public bool CheckProductAvailability(int? id){
            var productFind= _context.Product.Find(id);
            if (productFind !=null){return true;}
            else return false;
        }
        public Order findOrder(int id)
        {
            var order = _context.Orders.Find(id);
            return order;
        }
        public List<Order> AllOrders()
        {
            var orders = _context.Orders.Include(o => o.User).Include(o => o.Product).ToList();
            return orders;
        }
        public Order GetOrder(int ?id)
        {
            var orderDet = _context.Orders
                    .Include(o => o.User).Include(p => p.Product)
                    .FirstOrDefault(m => m.OrderId == id);
            return orderDet;
        }
    }
}