using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using p6.Models;

namespace p6.Controllers
{
    public class BloodRequestsController : Controller
    {
        private readonly SmartBloodDbContext _context;

        public BloodRequestsController(SmartBloodDbContext context)
        {
            _context = context;
        }

        // GET: BloodRequests
        public async Task<IActionResult> Index()
        {
            var smartBloodDbContext = _context.BloodRequests.Include(b => b.Hospital).Include(b => b.User);
            return View(await smartBloodDbContext.ToListAsync());
        }

        // GET: BloodRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests
                .Include(b => b.Hospital)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.RequestId == id);
            if (bloodRequest == null)
            {
                return NotFound();
            }

            return View(bloodRequest);
        }

        // GET: BloodRequests/Create
        public IActionResult Create()
        {
            ViewData["HospitalId"] = new SelectList(_context.Hospitals, "HospitalId", "HospitalId");
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: BloodRequests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RequestId,UserId,HospitalId,BloodGroup,RequiredUnits,RequiredDate,Urgency,RequestStatus,Description,CreatedDate")] BloodRequest bloodRequest)
        {
            ModelState.Remove("RequestStatus");
            ModelState.Remove("User");
            if (ModelState.IsValid)
            {
                _context.Add(bloodRequest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HospitalId"] = new SelectList(_context.Hospitals, "HospitalId", "HospitalId", bloodRequest.HospitalId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests.FindAsync(id);
            if (bloodRequest == null)
            {
                return NotFound();
            }
            ViewData["HospitalId"] = new SelectList(_context.Hospitals, "HospitalId", "HospitalId", bloodRequest.HospitalId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // POST: BloodRequests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RequestId,UserId,HospitalId,BloodGroup,RequiredUnits,RequiredDate,Urgency,RequestStatus,Description,CreatedDate")] BloodRequest bloodRequest)
        {
            ModelState.Remove("RequestStatus");
            ModelState.Remove("User");
            if (id != bloodRequest.RequestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bloodRequest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BloodRequestExists(bloodRequest.RequestId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["HospitalId"] = new SelectList(_context.Hospitals, "HospitalId", "HospitalId", bloodRequest.HospitalId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", bloodRequest.UserId);
            return View(bloodRequest);
        }

        // GET: BloodRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bloodRequest = await _context.BloodRequests
                .Include(b => b.Hospital)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.RequestId == id);
            if (bloodRequest == null)
            {
                return NotFound();
            }

            return View(bloodRequest);
        }

        // POST: BloodRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bloodRequest = await _context.BloodRequests.FindAsync(id);
            if (bloodRequest != null)
            {
                _context.BloodRequests.Remove(bloodRequest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BloodRequestExists(int id)
        {
            return _context.BloodRequests.Any(e => e.RequestId == id);
        }
    }
}
