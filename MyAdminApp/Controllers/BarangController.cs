using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAdminApp.Data;
using MyAdminApp.Models;

namespace MyAdminApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BarangController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BarangController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Barang
        public async Task<IActionResult> Index()
        {
            return View(await _context.Barang.ToListAsync());
        }

        // GET: Barang/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Barang/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaterialNumber,Description,MaterialGroup,UoM")] Barang barang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(barang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(barang);
        }

        // POST: Barang/Edit/MAT-001
        [HttpPost]
        [Route("Barang/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaterialNumber,Description,Price,Stock,UoM")] Barang barang)
        {
            // Cek apakah ID di URL (id) sama dengan ID di dalam model (barang.MaterialNumber)
            if (id != barang.MaterialNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(barang);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BarangExists(barang.MaterialNumber))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(barang);
        }

        private bool BarangExists(string id)
        {
            return _context.Barang.Any(e => e.MaterialNumber == id);
        }


       
    }
}