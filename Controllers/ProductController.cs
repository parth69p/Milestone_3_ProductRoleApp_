using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductRoleApp.Data;
using ProductRoleApp.Models;
using System.Linq;

namespace ProductRoleApp.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Product/ProductList
        public IActionResult ProductList()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // GET: Product/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Product/Create
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Products.Add(model);
            _context.SaveChanges();

            TempData["Success"] = $"Product \"{model.Name}\" has been successfully created!";
            return RedirectToAction("ProductList");
        }

        // GET: Product/Edit/5
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Product/Edit
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.Products.Update(model);
            _context.SaveChanges();

            TempData["Success"] = $"Product \"{model.Name}\" has been successfully updated!";
            return RedirectToAction("ProductList");
        }

        // GET: Product/Delete/5
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();

            TempData["Success"] = $"Product \"{product.Name}\" has been successfully deleted!";
            return RedirectToAction("ProductList");
        }
    }
}
