using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;

namespace TakealotAdminPortal.Controllers
{
    public class VehicleController : Controller
    {
        private readonly TakealotDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public VehicleController(TakealotDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Vehicle
        public async Task<IActionResult> Index()
        {
            var vehicles = await _context.Vehicles.Include(v => v.Warehouse).ToListAsync();
            return View(vehicles);
        }

        // GET: Vehicle/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .Include(v => v.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        // GET: Vehicle/Create
        public IActionResult Create()
        {
            ViewBag.Warehouses = GetWarehousesList();
            return View();
        }

        // POST: Vehicle/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vehicle vehicle)
        {
            // Check if license plate already exists
            if (_context.Vehicles.Any(v => v.LicensePlate == vehicle.LicensePlate))
            {
                ModelState.AddModelError("LicensePlate", "This license plate is already registered.");
            }

            // Handle file upload
            if (vehicle.ImageFile != null && vehicle.ImageFile.Length > 0)
            {
                var uploadResult = await UploadImage(vehicle.ImageFile);
                if (uploadResult.Success)
                {
                    vehicle.VehicleImagePath = uploadResult.FilePath;
                }
                else
                {
                    ModelState.AddModelError("ImageFile", uploadResult.ErrorMessage);
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(vehicle);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Vehicle added successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while saving the vehicle: " + ex.Message);
                }
            }

            ViewBag.Warehouses = GetWarehousesList();
            return View(vehicle);
        }

        // GET: Vehicle/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }

            ViewBag.Warehouses = GetWarehousesList();
            return View(vehicle);
        }

        // POST: Vehicle/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Vehicle vehicle)
        {
            if (id != vehicle.Id)
            {
                return NotFound();
            }

            // Check if license plate is unique (excluding current vehicle)
            if (_context.Vehicles.Any(v => v.LicensePlate == vehicle.LicensePlate && v.Id != vehicle.Id))
            {
                ModelState.AddModelError("LicensePlate", "License plate must be unique");
                ViewBag.Warehouses = GetWarehousesList();
                return View(vehicle);
            }

            // Handle file upload
            if (vehicle.ImageFile != null && vehicle.ImageFile.Length > 0)
            {
                var uploadResult = await UploadImage(vehicle.ImageFile);
                if (uploadResult.Success)
                {
                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(vehicle.VehicleImagePath))
                    {
                        DeleteImage(vehicle.VehicleImagePath);
                    }
                    vehicle.VehicleImagePath = uploadResult.FilePath;
                }
                else
                {
                    ModelState.AddModelError("ImageFile", uploadResult.ErrorMessage);
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehicle);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Vehicle updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehicleExists(vehicle.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.Warehouses = GetWarehousesList();
            return View(vehicle);
        }

        // GET: Vehicle/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vehicle = await _context.Vehicles
                .Include(v => v.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        // POST: Vehicle/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                // Delete associated image file
                if (!string.IsNullOrEmpty(vehicle.VehicleImagePath))
                {
                    DeleteImage(vehicle.VehicleImagePath);
                }

                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vehicle deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool VehicleExists(int id)
        {
            return _context.Vehicles.Any(e => e.Id == id);
        }

        private List<SelectListItem> GetWarehousesList()
        {
            return _context.Warehouses
                .Select(w => new SelectListItem
                {
                    Value = w.Id.ToString(),
                    Text = w.Name
                })
                .ToList();
        }

        private async Task<(bool Success, string FilePath, string ErrorMessage)> UploadImage(IFormFile imageFile)
        {
            try
            {
                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return (false, null, "Invalid file type. Only image files are allowed.");
                }

                // Validate file size (5MB max)
                if (imageFile.Length > 5 * 1024 * 1024)
                {
                    return (false, null, "File size too large. Maximum size is 5MB.");
                }

                // Create uploads directory if it doesn't exist
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "vehicles");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save the file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                // Return the relative path for database storage
                var relativePath = "/images/vehicles/" + uniqueFileName;
                return (true, relativePath, null);
            }
            catch (Exception ex)
            {
                return (false, null, "Error uploading file: " + ex.Message);
            }
        }

        private void DeleteImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(imagePath) && imagePath.StartsWith("/images/vehicles/"))
                {
                    var fileName = Path.GetFileName(imagePath);
                    var filePath = Path.Combine(_environment.WebRootPath, "images", "vehicles", fileName);

                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't throw - we don't want file deletion failures to stop the main operation
                Console.WriteLine($"Error deleting image file: {ex.Message}");
            }
        }
    }
}