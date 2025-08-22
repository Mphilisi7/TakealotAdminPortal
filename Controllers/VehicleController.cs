using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;

namespace TakealotAdminPortal.Controllers
{
    public class VehicleController : Controller
    {
        private readonly TakealotDbContext _db;
        public VehicleController(TakealotDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var list = await _db.Vehicles.Include(v => v.Warehouse).ToListAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Vehicle v)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
                return View(v);
            }
            if (await _db.Vehicles.AnyAsync(x => x.LicensePlate == v.LicensePlate))
            {
                ModelState.AddModelError("LicensePlate", "License plate must be unique.");
                ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
                return View(v);
            }
            _db.Add(v);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var v = await _db.Vehicles.FindAsync(id);
            if (v == null) return NotFound();
            ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
            return View(v);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Vehicle v)
        {
            if (id != v.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
                return View(v);
            }
            var exists = await _db.Vehicles.AnyAsync(x => x.LicensePlate == v.LicensePlate && x.Id != v.Id);
            if (exists)
            {
                ModelState.AddModelError("LicensePlate", "License plate must be unique.");
                ViewBag.WarehouseId = new SelectList(_db.Warehouses, "Id", "Name", v.WarehouseId);
                return View(v);
            }
            _db.Update(v);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var v = await _db.Vehicles.Include(x => x.Warehouse).FirstOrDefaultAsync(x => x.Id == id);
            return v == null ? NotFound() : View(v);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var v = await _db.Vehicles.FindAsync(id);
            if (v != null) _db.Vehicles.Remove(v);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
