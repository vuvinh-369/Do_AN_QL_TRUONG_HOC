using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LophocsController : Controller
    {
        private readonly QlUniversityContext _context;

        public LophocsController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Lophocs
        public async Task<IActionResult> Index()
        {
            // Dùng Include để lấy được thông tin của Khoa (hiển thị Mã Khoa ra bảng)
            var lophocs = _context.Lophocs.Include(l => l.Khoa);
            return View(await lophocs.ToListAsync());
        }

        // GET: Admin/Lophocs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs
                .Include(l => l.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lophoc == null) return NotFound();

            return View(lophoc);
        }

        // GET: Admin/Lophocs/Create
        public IActionResult Create()
        {
            // Đổ danh sách Khoa ra Dropdown (Lưu Id, Hiển thị MaKhoa)
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa");
            return View();
        }

        // POST: Admin/Lophocs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaLop,TenLop,KhoaId")] Lophoc lophoc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lophoc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // GET: Admin/Lophocs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs.FindAsync(id);
            if (lophoc == null) return NotFound();

            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // POST: Admin/Lophocs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaLop,TenLop,KhoaId")] Lophoc lophoc)
        {
            if (id != lophoc.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lophoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LophocExists(lophoc.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "MaKhoa", lophoc.KhoaId);
            return View(lophoc);
        }

        // GET: Admin/Lophocs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lophoc = await _context.Lophocs
                .Include(l => l.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lophoc == null) return NotFound();

            return View(lophoc);
        }

        // POST: Admin/Lophocs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var lophoc = await _context.Lophocs.FindAsync(id);
            if (lophoc != null)
            {
                _context.Lophocs.Remove(lophoc);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LophocExists(int? id)
        {
            return _context.Lophocs.Any(e => e.Id == id);
        }
    }
}