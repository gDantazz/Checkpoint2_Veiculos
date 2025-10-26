using Microsoft.AspNetCore.Mvc;
using Checkpoint2.Veiculos.Models;

namespace Checkpoint2.Veiculos.Controllers
{
    public class VehiclesController : Controller
    {
        // In-memory data store (for the assignment requirement: no DB)
        private static readonly List<Vehicle> _vehicles = new()
        {
            new Vehicle { Make = "Volkswagen", Model = "Fusca", Year = 1970, Type = VehicleType.Classic, PurchaseDate = new DateTime(2015,5,1), Description = "Fusca restaurado", IsForSale = true, Price = 35000m },
            new Vehicle { Make = "Ford", Model = "Mustang", Year = 1967, Type = VehicleType.Classic, PurchaseDate = new DateTime(2018,3,10), Description = "V8 original", IsForSale = false, Price = 120000m }
        };

        // GET: Vehicles
        public IActionResult Index(string? search)
        {
            var list = _vehicles.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();
                list = list.Where(v => v.Make.ToLower().Contains(search) || v.Model.ToLower().Contains(search));
                ViewBag.Search = search;
            }
            return View(list.OrderByDescending(v => v.Year).ToList());
        }

        // GET: Vehicles/Details/{id}
        public IActionResult Details(Guid id)
        {
            var v = _vehicles.FirstOrDefault(x => x.Id == id);
            if (v == null) return NotFound();
            return View(v);
        }

        // GET: Vehicles/Create
        public IActionResult Create()
        {
            return View(new Vehicle { PurchaseDate = DateTime.Today });
        }

        // POST: Vehicles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Vehicle vehicle)
        {
            if (!ModelState.IsValid) return View(vehicle);
            _vehicles.Add(vehicle);
            return RedirectToAction(nameof(Index));
        }

        // GET: Vehicles/Edit/{id}
        public IActionResult Edit(Guid id)
        {
            var v = _vehicles.FirstOrDefault(x => x.Id == id);
            if (v == null) return NotFound();
            return View(v);
        }

        // POST: Vehicles/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, Vehicle vehicle)
        {
            var existing = _vehicles.FirstOrDefault(x => x.Id == id);
            if (existing == null) return NotFound();
            if (!ModelState.IsValid) return View(vehicle);

            // update fields
            existing.Make = vehicle.Make;
            existing.Model = vehicle.Model;
            existing.Year = vehicle.Year;
            existing.Type = vehicle.Type;
            existing.PurchaseDate = vehicle.PurchaseDate;
            existing.Description = vehicle.Description;
            existing.IsForSale = vehicle.IsForSale;
            existing.Price = vehicle.Price;

            return RedirectToAction(nameof(Index));
        }

        // GET: Vehicles/Delete/{id}
        public IActionResult Delete(Guid id)
        {
            var v = _vehicles.FirstOrDefault(x => x.Id == id);
            if (v == null) return NotFound();
            return View(v); // confirmation page
        }

        // POST: Vehicles/DeleteConfirmed/{id}
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var v = _vehicles.FirstOrDefault(x => x.Id == id);
            if (v != null) _vehicles.Remove(v);
            return RedirectToAction(nameof(Index));
        }
    }
}
