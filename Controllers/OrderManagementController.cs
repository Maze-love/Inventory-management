using Ims.Actors;
using Ims.Data;
using Ims.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ims.Controllers
{
    public class OrderManagementController : Controller
    {
        // GET: OrderManagementController
        private readonly ApplicationDbContext _context;
        Manager mg;
        Inventory inventory;

        public OrderManagementController(ApplicationDbContext context)
        {
            mg = new Manager(context);
            inventory = new Inventory(context);
            _context = context;
            _context = context;     
        }
       
        public async Task<IActionResult> Index()
        {
            return View(mg.SeeOrders());
        }
        // GET Details
        public async Task<IActionResult> Details(int? id)
        {
                if (id == null)
                {
                    return NotFound();
                }

                var order =inventory.GetOrder(id);

                if (order == null)
                {
                    return NotFound();
                }

                return View(order);
        }
        public async Task<IActionResult> Edit(int? id)
        {
                    if (id == null)
                    {
                        return NotFound();
                    }

                    var order = await _context.Orders.FindAsync(id);
                    if (order == null)
                    {
                        return NotFound();
                    }
                    return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,UserId,ProductId,ProductAmount,OrderDate,Status")] Order order)
        {
                if (id != order.OrderId)
                {
                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Orders.Update(order);

                        await _context.SaveChangesAsync();
                        TempData["success"]= $"Status successfully changed!!";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!OrderExists(order.OrderId))
                        {
                            return NotFound();
                        }
                        else
                        {
                            throw;
                        }
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(order);
            }

            private bool OrderExists(int id)
            {
                return _context.Orders.Any(e => e.OrderId == id);
            }
            public async Task<IActionResult> Delete(int? id){
                if (id==null)
                {
                    return NotFound();
                }
                var order= await _context.Orders.Include(o=>o.User).Include(o=>o.Product).FirstOrDefaultAsync(m=>m.OrderId==id);
                if (order==null){
                    return NotFound();
                }
                return View(order);
            }
            // POST: Orders/Delete/5
            [HttpPost]
            [ValidateAntiForgeryToken] // Important for security!
            public async Task<IActionResult> Delete(int id)
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    return NotFound(); // Handle case where order doesn't exist
                }

                try
                {
                    _context.Orders.Remove(order);
                    await _context.SaveChangesAsync();
                    TempData["success"]= $"Orders Deleted successfully changed!!";

                }
                catch (DbUpdateException ex)
                {
                    // Log the exception for debugging
                    ModelState.AddModelError(string.Empty, $"Error deleting order: {ex.Message}");
                    return View(order); // Re-render the view with error message
                }

                return RedirectToAction("Index");
            }

            // ... other actions ...






    }
}
