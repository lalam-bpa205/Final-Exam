using FinalExam.Areas.Admin.ViewModels.Category;
using FinalExam.DAL.Context;
using FinalExam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FinalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _db;

        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IActionResult> Index()
        {
            List<Category>categories=await _db.Categories.ToListAsync();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateCategoryVM categoryVM)
        {
            if (!ModelState.IsValid) return View(categoryVM);
            Category category = new Category()
            {
                Name = categoryVM.Name
            };
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult>Delete(int? id)
        {
            if(id is null) return NotFound();
            Category? category=await _db.Categories.FindAsync(id);
            if(category is null) return NotFound();
            category.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id is null) return NotFound();
            Category? category = await _db.Categories.FindAsync(id);
            if (category is null) return NotFound();
            category.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult>Update(int? id)
        {
            if (id is null) return NotFound();
            Category? category = await _db.Categories.FindAsync(id);
            if (category is null) return NotFound();
            UpdateCategoryVM categoryVM = new UpdateCategoryVM()
            {
                Id = category.Id,
                Name = category.Name,
            };
            return View(categoryVM);
        }
        [HttpPost]
        public async Task<IActionResult>Update(UpdateCategoryVM categoryVM)
        {
            Category? oldCategory = await _db.Categories.FindAsync(categoryVM.Id);
            if (oldCategory is null) return NotFound();
            oldCategory.Id= categoryVM.Id;
            oldCategory.Name= categoryVM.Name;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
