using Microsoft.AspNetCore.Mvc;
using question2.Models;
using question2.Models;
using System.Collections.Generic;
using System.Linq;

namespace MvcGenericCrud.Controllers
{
    public abstract class GenericCrudController<T> : Controller where T : class, IEntity, new()
    {
        // Static in-memory list stored directly in the controller base
        protected static readonly List<T> _dataList = new List<T>();

        // GET: Index

        public virtual IActionResult Index()
        {
            return View(_dataList);
        }

        // GET: Create
        public virtual IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Create(T model)
        {
            if (ModelState.IsValid)
            {
                var maxId = _dataList.Any() ? _dataList.Max(x => x.Id) : 0;
                model.Id = maxId + 1;
                _dataList.Add(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Edit
        public virtual IActionResult Edit(int id)
        {
            var item = _dataList.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual IActionResult Edit(T model)
        {
            if (ModelState.IsValid)
            {
                var existing = _dataList.FirstOrDefault(x => x.Id == model.Id);
                if (existing != null)
                {
                    // Copy properties over
                    foreach (var prop in typeof(T).GetProperties())
                    {
                        if (prop.Name != "Id")
                        {
                            prop.SetValue(existing, prop.GetValue(model));
                        }
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Delete
        public virtual IActionResult Delete(int id)
        {
            var item = _dataList.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }
        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public virtual IActionResult DeleteConfirmed(int id)
        {
            var item = _dataList.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                _dataList.Remove(item);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
