using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HanesKMVCApp.Models;

namespace HanesKMVCApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MagazinesController : Controller
    {
        private readonly MagazinesContext _context;

        public MagazinesController(MagazinesContext context)
        {
            _context = context;
        }

        // GET: Magazines
        public async Task<IActionResult> Index()
        {
            return View(await _context.MagazineIssues.ToListAsync());
        }

        // GET: Magazines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var magazines = await _context.MagazineIssues
                .FirstOrDefaultAsync(m => m.ID == id);
            if (magazines == null)
            {
                return NotFound();
            }

            return View(magazines);
        }

        // GET: Magazines/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Magazines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title")] Magazines magazines)
        {
            if (ModelState.IsValid)
            {
                _context.Add(magazines);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(magazines);
        }

        // GET: Magazines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var magazines = await _context.MagazineIssues.FindAsync(id);
            if (magazines == null)
            {
                return NotFound();
            }
            return View(magazines);
        }

        // POST: Magazines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title")] Magazines magazines)
        {
            if (id != magazines.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(magazines);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MagazinesExists(magazines.ID))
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
            return View(magazines);
        }

        // GET: Magazines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var magazines = await _context.MagazineIssues
                .FirstOrDefaultAsync(m => m.ID == id);
            if (magazines == null)
            {
                return NotFound();
            }

            return View(magazines);
        }

        // POST: Magazines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var magazines = await _context.MagazineIssues.FindAsync(id);
            if (magazines != null)
            {
                _context.MagazineIssues.Remove(magazines);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MagazinesExists(int id)
        {
            return _context.MagazineIssues.Any(e => e.ID == id);
        }
    }
}
