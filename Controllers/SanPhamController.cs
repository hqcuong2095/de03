using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;
using ShoppingWeb.Models;

namespace ShoppingWeb.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly ShoppingDbContext _context;

        public SanPhamController(ShoppingDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.DbMode = _context.Database.IsInMemory() ? "In-Memory" : "PostgreSQL";
            var list = await _context.SanPhams
                .Include(s => s.DanhMuc)
                .OrderBy(s => s.Ma)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.DanhMucs = new SelectList(
                await _context.DanhMucs.OrderBy(d => d.Ma).ToListAsync(), "Ma", "Ten");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham)
        {
            if (await _context.SanPhams.AnyAsync(s => s.Ma == sanPham.Ma))
            {
                ModelState.AddModelError("Ma", "Mã sản phẩm đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                _context.SanPhams.Add(sanPham);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.DanhMucs = new SelectList(
                await _context.DanhMucs.OrderBy(d => d.Ma).ToListAsync(), "Ma", "Ten", sanPham.DanhMucMa);
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp != null)
            {
                _context.SanPhams.Remove(sp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}