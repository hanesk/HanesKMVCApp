using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HanesKMVCApp.Models;

namespace HanesKMVCApp.Controllers
{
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

       

        private bool MagazinesExists(int id)
        {
            return _context.MagazineIssues.Any(e => e.ID == id);
        }
    }
}
