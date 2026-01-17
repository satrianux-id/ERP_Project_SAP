using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAdminApp.Data;
using MyAdminApp.Models;

namespace MyAdminApp.Controllers
{
    public class GoodsReceiptController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsReceiptController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Menampilkan daftar PO yang siap diterima
        public async Task<IActionResult> Index()
        {
            var pos = await _context.PurchaseOrder.Include(p => p.Vendor).ToListAsync();
            return View(pos);
        }

        // Proses Update Stok & Pencatatan Log
        [HttpPost]
        public async Task<IActionResult> ProcessGR(string id)
        {
            // 1. Cari PO berdasarkan Nomor PO
            var po = await _context.PurchaseOrder
                .Include(p => p.Items)
                .FirstOrDefaultAsync(m => m.PONumber == id);

            // Validasi: Jika PO sudah pernah diproses, jangan proses lagi
            if (po == null || po.Status == 1)
            {
                TempData["Error"] = "PO sudah diproses atau tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                foreach (var item in po.Items)
                {
                    // 2. Update Stok di Master Barang
                    var barang = await _context.Barang
                        .FirstOrDefaultAsync(b => b.MaterialNumber == item.MaterialNumber);

                    if (barang != null)
                    {
                        barang.Stock += item.Quantity;
                        _context.Update(barang);

                        // 3. MASUKKAN KODE STEP B DI SINI: Mencatat Riwayat Stok (Log)
                        _context.StockLog.Add(new StockLog
                        {
                            MaterialNumber = item.MaterialNumber,
                            Description = "Penerimaan Barang (GR) dari PO: " + po.PONumber,
                            QuantityChange = item.Quantity,
                            TransactionType = "IN (Masuk)",
                            TransactionDate = DateTime.Now,
                            ReferenceNumber = po.PONumber
                        });
                    }
                }

                // 4. Ubah status PO menjadi 1 (Selesai/Completed)
                po.Status = 1;
                _context.Update(po);

                // 5. Simpan semua perubahan ke Database sekaligus
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Berhasil! Stok diperbarui dan riwayat telah dicatat untuk PO {id}.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Gagal memproses: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}