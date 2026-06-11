using FinalExam.Areas.Admin.ViewModels.Product;
using FinalExam.DAL.Context;
using FinalExam.Models;
using FinalExam.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace FinalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext db,IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product>products=await _db.Products
                .Include(p=>p.Category)
                .ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories=await _db.Categories.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateProductVM productVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if(!ModelState.IsValid) return View(productVM);
            if(productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "File is required");
                return View(productVM);
            }
            if (!productVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(productVM);
            }
            if (productVM.ImageFile.Length>2*1024*1024)
            {
                ModelState.AddModelError("ImageFile", "File cannot be exceed 2MB");
                return View(productVM);
            }
            Product product = new Product()
            {
                Name = productVM.Name,
                Description = productVM.Description,
                CategoryId = productVM.CategoryId,
                ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products")
            };
            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            Product? product = await _db.Products.FindAsync(id);
            if (product is null) return NotFound();
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Product? product = await _db.Products.FindAsync(id);
            if (product is null) return NotFound();
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int? id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (id is null) return NotFound();
            Product? product = await _db.Products.FindAsync(id);
            if (product is null) return NotFound();
            UpdateProductVM productVM = new UpdateProductVM()
            {
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                ImageUrl = product.ImageUrl,
            };
            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdateProductVM productVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (!ModelState.IsValid) return View(productVM);
            if (productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "File is required");
                return View(productVM);
            }
            if (!productVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View(productVM);
            }
            if (productVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File cannot be exceed 2MB");
                return View(productVM);
            }
            Product? oldProduct = await _db.Products.FindAsync(productVM.Id);
            if (oldProduct is null) return NotFound();
            oldProduct.Name = productVM.Name;
            oldProduct.Description = productVM.Description;
            oldProduct.CategoryId = productVM.CategoryId;
            oldProduct.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
