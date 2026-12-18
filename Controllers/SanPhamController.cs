using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;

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
    }
}