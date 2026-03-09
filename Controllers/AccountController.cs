using Ims.Data;
using Ims.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ims.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _contex;
        public AccountController(ApplicationDbContext contex)
        {
            _contex= contex;
        }
        // GET: AccountController
        public ActionResult Index()
        { 
            return View(_contex.Users.ToList());
        }
        //GET: for displaying the users
        public ActionResult Create()
        {
            return View();
        }
        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User us1){
            if (ModelState.IsValid){
              
                _contex.Users.Add(us1);
                _contex.SaveChanges();
                TempData["success"]= $"User Created successfully!!";
                return RedirectToAction("index");

            }
            return View(us1);
        }
        // displaying the customers details.
        public ActionResult Details(int? id){
            
            if (id==null){
                return NotFound();
            }
            var user= _contex.Users.Include(u=>u.Orders).FirstOrDefault(m=>m.UserId==id);
            if (user==null){
                return NotFound();
            }
            return View(user);
        }
        /*--- Deleting Customers--*/
         //GET
        public IActionResult Delete(int ?id){
           
         var user= _contex.Users.Find(id);

            if (user==null){
                return NotFound();
            }
            return View(user);

        }
        //POST
        [HttpPost]
         public IActionResult Delete(int id){
            var user= _contex.Users.Find(id);
            if (user!=null){
                _contex.Remove(user);
                _contex.SaveChanges();
               TempData["success"]= $"Users Deleted successfully!!";

            }
            
            return RedirectToAction("Index");
        }

    }
}
