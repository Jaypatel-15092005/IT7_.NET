using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using question_5.Models;

namespace question_5.Controllers
{
    public class MobileInfoesController : Controller
    {
        private readonly MobileStoreDbContext _context;

        public MobileInfoesController(MobileStoreDbContext context)
        {
            _context = context;
        }

        // GET: MobileInfoes
        public async Task<IActionResult> Index()
        {
            var mobileStoreDbContext = _context.MobileInfos.Include(m => m.Manufacturer);
            return View(await mobileStoreDbContext.ToListAsync());
        }

        // GET: MobileInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos
                .Include(m => m.Manufacturer)
                .FirstOrDefaultAsync(m => m.MobileId == id);
            if (mobileInfo == null)
            {
                return NotFound();
            }

            return View(mobileInfo);
        }

        // GET: MobileInfoes/Create
        public IActionResult Create()
        {
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "ManufacturerId", "ManufacturerId");
            return View();
        }

        // POST: MobileInfoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MobileId,MobileName,Price,Ram,ManufacturerId")] MobileInfo mobileInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mobileInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "ManufacturerId", "ManufacturerId", mobileInfo.ManufacturerId);
            return View(mobileInfo);
        }

        // GET: MobileInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos.FindAsync(id);
            if (mobileInfo == null)
            {
                return NotFound();
            }
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "ManufacturerId", "ManufacturerId", mobileInfo.ManufacturerId);
            return View(mobileInfo);
        }

        // POST: MobileInfoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MobileId,MobileName,Price,Ram,ManufacturerId")] MobileInfo mobileInfo)
        {
            if (id != mobileInfo.MobileId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mobileInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MobileInfoExists(mobileInfo.MobileId))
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
            ViewData["ManufacturerId"] = new SelectList(_context.Manufacturers, "ManufacturerId", "ManufacturerId", mobileInfo.ManufacturerId);
            return View(mobileInfo);
        }

        // GET: MobileInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileInfo = await _context.MobileInfos
                .Include(m => m.Manufacturer)
                .FirstOrDefaultAsync(m => m.MobileId == id);
            if (mobileInfo == null)
            {
                return NotFound();
            }

            return View(mobileInfo);
        }

        // POST: MobileInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mobileInfo = await _context.MobileInfos.FindAsync(id);
            if (mobileInfo != null)
            {
                _context.MobileInfos.Remove(mobileInfo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MobileInfoExists(int id)
        {
            return _context.MobileInfos.Any(e => e.MobileId == id);
        }
    }
}
