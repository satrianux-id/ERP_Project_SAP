using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAdminApp.Data;
using MyAdminApp.Models;

namespace MyAdminApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PurchaseOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pos = await _context.PurchaseOrder.Include(p => p.Vendor).ToListAsync();
            return View(pos);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var purchaseOrder = await _context.PurchaseOrder
                .Include(p => p.Vendor)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Barang)
                .FirstOrDefaultAsync(m => m.PONumber == id);

            if (purchaseOrder == null) return NotFound();

            return View(purchaseOrder);
        }

        public IActionResult Create()
        {
            ViewBag.PONumber = "PO-" + DateTime.Now.Ticks.ToString().Substring(0, 8);
            ViewBag.VendorList = _context.Vendor.ToList();
            ViewBag.BarangList = _context.Barang.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder po)
        {
            // MENGHAPUS SEMUA ERROR VALIDASI OTOMATIS YANG MENGGANGGU
            ModelState.Clear();

            // Isi data pendukung secara manual
            po.PODate = DateTime.Now;
            if (po.Items == null || !po.Items.Any())
            {
                ModelState.AddModelError("", "Tidak dapat membuat PO tanpa item barang!");
                // ... kembalikan ke View
            }

            if (po.Items != null && po.Items.Count > 0)
            {
                po.TotalAmount = po.Items.Sum(i => i.Quantity * i.UnitPrice);

                // Pastikan setiap item memiliki nomor PO yang sama
                foreach (var item in po.Items)
                {
                    item.PONumber = po.PONumber;
                }

                try
                {
                    _context.Add(po);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Gagal simpan ke database: " + ex.Message);
                }
            }
            else
            {
                ModelState.AddModelError("", "Minimal harus ada 1 item barang.");
            }



            // Jika gagal, isi kembali dropdown
            ViewBag.VendorList = _context.Vendor.ToList();
            ViewBag.BarangList = _context.Barang.ToList();
            ViewBag.PONumber = po.PONumber;
            return View(po);
        }


        public async Task<IActionResult> Print(string id)
        {
            var po = await _context.PurchaseOrder
                .Include(p => p.Vendor)
                .Include(p => p.Items).ThenInclude(i => i.Barang)
                .FirstOrDefaultAsync(m => m.PONumber == id);

            return View(po); // Buat View khusus print yang tampilannya bersih
        }

    }
}