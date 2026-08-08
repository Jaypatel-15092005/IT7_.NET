using Microsoft.AspNetCore.Mvc;
using question3.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace question3.Controllers
{
    public class vehicleController : Controller
    {
        // In-memory static list (No database)
        private static readonly List<smartvehicle> _fleetDb = new()
        {
            new smartvehicle { Id = 1, Vin = "VIN-88102", Model = "CyberCab X", City = "London", Battery = 85, RangeKm = 420.0, IsCharging = false, Odometer = 14500.5, Autonomy = "Level 5", Status = "Active", Firmware = 11.4, NeedUpgrade = false, Manager = "Sarah Chen", ServiceDate = DateTime.Now.AddDays(-30), Revenue = 18500.00m },
            new smartvehicle { Id = 2, Vin = "VIN-99231", Model = "Urban Pod", City = "New York", Battery = 12, RangeKm = 35.0, IsCharging = true, Odometer = 32000.0, Autonomy = "Level 4", Status = "Charging", Firmware = 10.8, NeedUpgrade = true, Manager = "Marcus Vance", ServiceDate = DateTime.Now.AddDays(-90), Revenue = 29400.50m }
        };

        // GET: Index with Advanced Search
        public IActionResult Index(string? cityFilter, string? statusFilter, bool? lowBattOnly, int? minBatt)
        {
            var query = _fleetDb.AsQueryable();

            if (!string.IsNullOrEmpty(cityFilter))
                query = query.Where(v => v.City.Contains(cityFilter, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(v => v.Status == statusFilter);

            if (lowBattOnly == true)
                query = query.Where(v => v.Battery < 20);

            if (minBatt.HasValue)
                query = query.Where(v => v.Battery >= minBatt.Value);
               
            var viewModel = new Vehiclesearch
            {
                city = cityFilter,
                Status = statusFilter,
                LowBattOnly = lowBattOnly,
                MinBatt = minBatt,
                Results = query.ToList()
            };

            return View(viewModel);
        }

        // GET: Create
        public IActionResult Create() => View();

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(smartvehicle smartvehicle)
        {
            if (ModelState.IsValid)
            {
                int newId = _fleetDb.Any() ? _fleetDb.Max(v => v.Id) + 1 : 1;
                var newVehicle = smartvehicle with { Id = newId }; // Record immutable copy syntax
                _fleetDb.Add(newVehicle);
                return RedirectToAction(nameof(Index));
            }
            return View(smartvehicle);
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var vehicle = _fleetDb.FirstOrDefault(v => v.Id == id);
            if (vehicle == null) return NotFound();
            return View(vehicle);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(smartvehicle vehicle)
        {
            if (ModelState.IsValid)
            {
                var index = _fleetDb.FindIndex(v => v.Id == vehicle.Id);
                if (index != -1)
                {
                    _fleetDb[index] = vehicle;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(vehicle);
        }

        // GET: Delete
        public IActionResult Delete(int id)
        {
            var vehicle = _fleetDb.FirstOrDefault(v => v.Id == id);
            if (vehicle == null) return NotFound();
            return View(vehicle);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var vehicle = _fleetDb.FirstOrDefault(v => v.Id == id);
            if (vehicle != null) _fleetDb.Remove(vehicle);
            return RedirectToAction(nameof(Index));
        }
    }
}