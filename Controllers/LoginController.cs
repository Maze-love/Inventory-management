using Ims.Data;
using Ims.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;

namespace Ims.Controllers
{
    public class LoginController : Controller
    {
          private readonly ApplicationDbContext _context;
        public LoginController(ApplicationDbContext context)
        {
            _context= context;
        }
        // GET: LoginController
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(Login model){
            if (ModelState.IsValid){
                var user= _context.Users.FirstOrDefault(u=>u.UserName == model.Username && u.Password== model.Password);
                if (user!=null){
                    HttpContext.Session.SetString("Username", user.UserName);
                    HttpContext.Session.SetString("role", user.Role);
                    HttpContext.Session.SetInt32("id", user.UserId);
                    if (user.Role == "Manager")
                        return RedirectToAction("Index", "ProductManager");
                    else if (user.Role == "Admin")
                        return RedirectToAction("Index", "Account");
                    else if (user.Role == "Customer")
                        return RedirectToAction("Index", "Customer");
                }
                else {
                    
                }
            }
                return View(model);

        }
        public ActionResult Logout(){
            HttpContext.Session.Remove("Username");
            HttpContext.Session.Remove("role");
            HttpContext.Session.Remove("id");

            return RedirectToAction("Index","Home");
        }

    }
}
