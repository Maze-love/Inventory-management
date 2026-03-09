using Ims.Actors;
using Ims.Data;
using Ims.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Ims.Actors
{
    public class Customer
    {
        // inherits Users(it can login + has username,password)
        // makes order*
        //sees order
        //deletes order
        // see products
        private Inventory products;
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public int? id { get; set; }
        public Customer(Inventory prod, ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            products = prod;
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            id = _httpContextAccessor.HttpContext?.Session.GetInt32("id");
        }
        public List<Product> SeeProduct() {
            return products.ViewItem();
        }
        public void PlaceOrder(OrderRequest orderRequest, int useId) {

            var item = orderRequest;

            var prod = products.GetProduct(item.Product.ProductId);
            if (prod == null || prod.Amount < item.Quantity) {
                // throws errors or.. 
                throw new Exception($"Insufficient stock for the Product");
            }
            // adding to the order table.
            var order = new Order() {
                ProductId = prod.ProductId,
                UserId = item.CustomerId,
                ProductAmount = item.Quantity,
                OrderDate = item.OrderDate,
                Status = OrderStatus.Pending
            };
            prod.Amount -= item.Quantity; // updating the inventory
            _context.Orders.Add(order);// adding single order
            _context.SaveChanges();

        }
        public bool CancelProduct(int id)
        {
            var order = products.findOrder(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges(); 
                return true;
            }
            else { return false; }

        }
        public List<Order> RecentRequests()
        {
            var userOrders= _context.Orders.Include(o => o.User).Include(o => o.Product).Where(o => o.UserId == id).ToList();
            return userOrders;
        }
        

    }
}
