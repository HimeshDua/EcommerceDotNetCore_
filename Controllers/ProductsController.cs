using Ecommerce.Context;
using Ecommerce.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Ecommerce.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> Products = new List<Product>();
        private readonly AppDbContext _context;



        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Products
        [Route("/")]
        public async Task<IActionResult> Index()
        {
            Products = await _context.Products.ToListAsync();
            return View(Products);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        [Route("/products/create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("/products/create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? ImageFile)
        {

            if (!ModelState.IsValid) {
                return View(product);
            }

            //string? imagePath = null;
            //if (image != null)
            //{
            //    var fileName = $"{Guid.NewGuid()}-{Path.GetFileName(image.FileName)}";
            //    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

            //    using (var stream = new FileStream(filePath, FileMode.Create))
            //    {
            //        await image.CopyToAsync(stream);
            //    }

            //    imagePath = Path.Combine("images", fileName);
            //}


            if (ImageFile != null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");

                var uniqueFileName = $"{Guid.NewGuid()}-{Path.GetFileName(ImageFile.FileName)}";
                //string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                 ImageFile.CopyTo(stream);
                }

                product.ImageURL = uniqueFileName;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product updatedProduct)
        {
            if (id != updatedProduct.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(updatedProduct);

            _context.Update(updatedProduct);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
