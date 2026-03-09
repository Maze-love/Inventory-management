using Azure.Core;
using Ims.Actors;
using Ims.Data;
using Ims.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Ims.Controllers
{
    public class ProductManagerController : Controller
    {
        private readonly ApplicationDbContext _context;
        Manager mg;
        Inventory inventory;

        public ProductManagerController(ApplicationDbContext context)
        {
            mg = new Manager(context);
            inventory = new Inventory(context);
            _context = context;
        }
        // GET: ProductManagerController
        public ActionResult Index()// product
        {
            return View(mg.ViewInventory());
        }
        // category
        public ActionResult Index2()
        {

            return View(mg.ViewCategory());
        }
        //Get
        public ActionResult AddProduct()
        {
            ViewData["Categories"] = new SelectList(_context.Category, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        public ActionResult AddProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                mg.AddItem(product);
                return RedirectToAction("index");
            }
            ViewData["Categories"] = new SelectList(_context.Category, "CategoryId", "CategoryName");

            return View(product);
        }
        //Get
        public ActionResult AddCategory()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AddCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                mg.AddCategory(category);
                return RedirectToAction("index2");
            }
            return View(category);
        }


        /*---Edit  for categories--*/
        // GET
        public IActionResult EditCategory(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var cat = inventory.GetCategory(id);
            if (cat == null)
            {
                return NotFound();
            }
            return View(cat);
        }
        // post
        [HttpPost]
        public IActionResult EditCategory(Category category)
        {
            if (ModelState.IsValid)
            {
                mg.EditCategory(category);
                return RedirectToAction("Index2");
            }
            return View(category);
        }
        /*-- Edit for Product --*/
        // GET
        public IActionResult EditProduct(int? id)
        {

            if (id == null || id == 0)
            {
                return NotFound();
            }
            // var productform= _context.Product.Find(id);
            var prod = inventory.GetProduct(id);
            if (prod == null)
            {
                return NotFound();
            }
            ViewData["Categories"] = new SelectList(_context.Category, "CategoryId", "CategoryName");

            return View(prod);
        }
        // post
        [HttpPost]
        public IActionResult EditProduct(Product prod)
        {

            if (ModelState.IsValid)
            {
                mg.EditProduct(prod);
                return RedirectToAction("Index");
            }
            ViewData["Categories"] = new SelectList(_context.Category, "CategoryId", "CategoryName");

            return View(prod);
        }
        // Get 
        // Details of the Product
        public IActionResult DetailProduct(int? id)
        {
            var prod = inventory.GetProduct(id);
            if (prod != null)
            {
                return View(prod);
            }
            else
                return NotFound();
        }
        /*--- Delete  category --*/
        //GET
        public IActionResult DeleteCategory(int? id)
        {
            var cat = _context.Category.Include(c => c.Products).FirstOrDefault(c => c.CategoryId == id);

            if (cat == null)
            {
                return NotFound();
            }
            return View(cat);

        }
        //POST
        [HttpPost]
        public IActionResult DeleteCategory(int id)
        {
            var cat = inventory.GetCategory(id);
            if (cat != null)
            {
                mg.DeleteCategory(cat);
            }
            return RedirectToAction("Index2");

        }

        /*--Delete product-*/
        //GET
        public IActionResult DeleteProduct(int? id)
        {
            var prod = inventory.GetProduct(id);
            if (prod == null)
            {
                return NotFound();
            }
            return View(prod);

        }
        //POST
        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var prod = inventory.GetProduct(id);
            if (prod != null)
            {
                mg.DeleteProduct(prod);
            }
            else
            {
                return NotFound();
            }
            return RedirectToAction("index");

        }


    }
}
