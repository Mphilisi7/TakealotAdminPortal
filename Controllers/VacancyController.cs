using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;

namespace TakealotAdminPortal.Controllers
{
    public class VacancyController : Controller
    {
        private readonly TakealotDbContext _db;
        public VacancyController(TakealotDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Vacancies.Include(v => v.Warehouse).ToListAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            // FIX: Change from WarehouseId to Warehouses to match the view
            ViewBag.Warehouses = new SelectList(_db.Warehouses, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Add this for security
        public async Task<IActionResult> Create(Vacancy v)
        {
            if (ModelState.IsValid)
            {
                _db.Add(v);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vacancy created successfully!";
                return RedirectToAction(nameof(Index));
            }

            // FIX: Repopulate the dropdown if validation fails
            ViewBag.Warehouses = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
            return View(v);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var v = await _db.Vacancies.FindAsync(id);
            if (v == null) return NotFound();

            // FIX: Change from WarehouseId to Warehouses
            ViewBag.Warehouses = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
            return View(v);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Add this for security
        public async Task<IActionResult> Edit(int id, Vacancy v)
        {
            if (id != v.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _db.Update(v);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vacancy updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            // FIX: Repopulate the dropdown if validation fails
            ViewBag.Warehouses = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
            return View(v);
        }

        public async Task<IActionResult> Details(int id)
        {
            var v = await _db.Vacancies.Include(x => x.Warehouse).FirstOrDefaultAsync(x => x.Id == id);
            return v == null ? NotFound() : View(v);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var v = await _db.Vacancies.Include(x => x.Warehouse).FirstOrDefaultAsync(x => x.Id == id);
            return v == null ? NotFound() : View(v);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken] // Add this for security
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var v = await _db.Vacancies.FindAsync(id);
            if (v != null)
            {
                _db.Vacancies.Remove(v);
                await _db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vacancy deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}