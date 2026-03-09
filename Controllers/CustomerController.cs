
using Ims.Actors;
using Ims.Data;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ims.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private Customer customer;
        private readonly Inventory _inventory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context= context;
            _inventory= new Inventory(context);
            _httpContextAccessor = httpContextAccessor;

            customer = new Customer(_inventory,_context,_httpContextAccessor);

        }
        // GET: CustomerController
        public ActionResult Index()
        {
           
            return View(customer.SeeProduct());
        }
        //Get

        public ActionResult SubmitOrder(int ?id){
            var orderForm= new OrderRequest();
            var prod= _inventory.GetProduct(id);
          
            if (prod==null){
                return NotFound();
            }
            else {
                orderForm.Product.ProductId= prod.ProductId;
                orderForm.Product.Name= prod.Name;
                orderForm.Product.Price= prod.Price;
                orderForm.CustomerId =(int)customer.id;
                return View(orderForm);// should return simple partially filled form.
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitOrder(OrderRequest orderRequest,int useId){
            if (ModelState.IsValid){
                try{
                 customer.PlaceOrder(orderRequest,useId);
                TempData["success"]= $"Order Created successfully!!";

                return RedirectToAction("index");

                }
                catch(Exception e){

                    //ModelState.AddModelError("",e.Message);
                    TempData["warning"] = $"unable to process the order";
        
                    return View(orderRequest);
                }
               
            }
            else {
                return View(orderRequest);
            }
        }
        // GEt
        // get orders.

        public ActionResult RecentOrders(){
            TempData["success"] = $"your order is sent!!";

            return View(customer.RecentRequests());
        }
        public ActionResult Cancel(int id)
        {
  
            if (customer.CancelProduct(id))
            {
                TempData["success"] = $" order just cancelled!!";

                return RedirectToAction("Index");

            }
            return View();

        }

    }
}
