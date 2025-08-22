using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;

namespace TakealotAdminPortal.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly TakealotDbContext _db;
        public WarehouseController(TakealotDbContext db) { _db = db; }

        public async Task<IActionResult> Index(string? q)
        {
            var data = _db.Warehouses.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                data = data.Where(w => w.Name.Contains(q));
            return View(await data.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Warehouse w)
        {
            if (!ModelState.IsValid) return View(w);
            _db.Add(w);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var w = await _db.Warehouses.FindAsync(id);
            return w == null ? NotFound() : View(w);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Warehouse w)
        {
            if (id != w.Id) return BadRequest();
            if (!ModelState.IsValid) return View(w);
            _db.Update(w);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var w = await _db.Warehouses.FindAsync(id);
            return w == null ? NotFound() : View(w);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var w = await _db.Warehouses.FindAsync(id);
            if (w != null) _db.Warehouses.Remove(w);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var w = await _db.Warehouses
                .Include(x => x.Vehicles)
                .Include(x => x.Vacancies)
                .FirstOrDefaultAsync(x => x.Id == id);
            return w == null ? NotFound() : View(w);
        }
    }
}

