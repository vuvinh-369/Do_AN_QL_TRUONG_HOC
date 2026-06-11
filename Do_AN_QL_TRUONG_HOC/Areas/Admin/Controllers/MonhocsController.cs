using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MonhocsController : Controller
    {
        private readonly QlUniversityContext _context;

        public MonhocsController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Monhocs
        public async Task<IActionResult> Index()
        {
            // Thêm Include để hiển thị tên Khoa quản lý môn học
            var monhocs = _context.Monhocs.Include(m => m.Khoa);
            return View(await monhocs.ToListAsync());
        }

        // GET: Admin/Monhocs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var monhoc = await _context.Monhocs
                .Include(m => m.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (monhoc == null) return NotFound();

            return View(monhoc);
        }

        // GET: Admin/Monhocs/Create
        public IActionResult Create()
        {
            // Nạp danh sách Khoa ra Dropdown
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa");
            return View();
        }

        // POST: Admin/Monhocs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaMon,TenMon,SoTinChi,KhoaId")] Monhoc monhoc)
        {
            ModelState.Remove("Khoa"); // Bỏ qua validate object Khoa
            if (ModelState.IsValid)
            {
                _context.Add(monhoc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", monhoc.KhoaId);
            return View(monhoc);
        }

        // GET: Admin/Monhocs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var monhoc = await _context.Monhocs.FindAsync(id);
            if (monhoc == null) return NotFound();

            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", monhoc.KhoaId);
            return View(monhoc);
        }

        // POST: Admin/Monhocs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MaMon,TenMon,SoTinChi,KhoaId")] Monhoc monhoc)
        {
            if (id != monhoc.Id) return NotFound();

            ModelState.Remove("Khoa");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(monhoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MonhocExists(monhoc.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", monhoc.KhoaId);
            return View(monhoc);
        }

        // GET: Admin/Monhocs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var monhoc = await _context.Monhocs
                .Include(m => m.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (monhoc == null) return NotFound();

            return View(monhoc);
        }

        // POST: Admin/Monhocs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var monhoc = await _context.Monhocs.FindAsync(id);
            if (monhoc != null)
            {
                _context.Monhocs.Remove(monhoc);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MonhocExists(int id)
        {
            return _context.Monhocs.Any(e => e.Id == id);
        }
    }
}