using FinalExam.DAL.Context;
using FinalExam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FinalExam.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Product>products=await _db.Products
                .Include(p=>p.Category)
                .ToListAsync();
            return View(products);
        }
        public async Task<IActionResult>Details(int? id)
        {
            if(id is null) return NotFound();
            Product? product = await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            if(product is null) return NotFound();
            return View(product);
        }
    }
}
