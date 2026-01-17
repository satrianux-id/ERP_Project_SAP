using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MyAdminApp.Controllers
{
    [Authorize(Roles = "Admin")] // Hanya User dengan Role Admin yang bisa akses
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        // READ: Menampilkan Daftar User
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }


        // GET: Tampilan Edit
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: Simpan Perubahan
        [HttpPost]
        public async Task<IActionResult> EditUser(string id, string newEmail)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                user.Email = newEmail;
                user.UserName = newEmail;
                await _userManager.UpdateAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }


        // DELETE: Menghapus User
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}