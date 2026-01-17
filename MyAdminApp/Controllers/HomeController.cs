using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAdminApp.Data;
using MyAdminApp.Models;

namespace MyAdminApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        // Constructor untuk memanggil Database Context
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // 1. Mengambil data ringkasan untuk Widget Dashboard
                ViewBag.TotalBarang = await _context.Barang.CountAsync();
                ViewBag.TotalVendor = await _context.Vendor.CountAsync();

                // Hitung PO yang statusnya masih 0 (Pending/Belum diterima)
                ViewBag.PendingPO = await _context.PurchaseOrder.Where(p => p.Status == 0).CountAsync();

                // Hitung total stok dari semua barang
                ViewBag.TotalStockValue = await _context.Barang.SumAsync(b => b.Stock);

                // Mengambil barang yang stoknya di bawah 10 (Critical Stock)
                ViewBag.LowStockItems = await _context.Barang
                    .Where(b => b.Stock < 10)
                    .ToListAsync();

                // 2. Ambil 5 transaksi PO terakhir untuk ditampilkan di tabel Dashboard
                var recentPOs = await _context.PurchaseOrder
                    .Include(v => v.Vendor)
                    .OrderByDescending(p => p.PODate)
                    .Take(5)
                    .ToListAsync();

                return View(recentPOs);
            }
            catch (Exception)
            {
                // Jika database masih kosong/error, set nilai default agar tidak crash
                ViewBag.TotalBarang = 0;
                ViewBag.TotalVendor = 0;
                ViewBag.PendingPO = 0;
                ViewBag.TotalStockValue = 0;
                return View(new List<PurchaseOrder>());
            }



        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}