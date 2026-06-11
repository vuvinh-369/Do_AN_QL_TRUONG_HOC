using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")] // BẮT BUỘC
    public class HockiesController : Controller
    {
        private readonly QlUniversityContext _context;

        public HockiesController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Hockies
        public async Task<IActionResult> Index()
        {
            // Sắp xếp theo ngày bắt đầu giảm dần (Học kỳ mới nhất lên đầu)
            var hockies = await _context.Hockies.OrderByDescending(h => h.NgayBatDau).ToListAsync();
            return View(hockies);
        }

        // GET: Admin/Hockies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FirstOrDefaultAsync(m => m.Id == id);
            if (hocky == null) return NotFound();

            return View(hocky);
        }

        // GET: Admin/Hockies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Hockies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaHk,NamHoc,NgayBatDau,NgayKetThuc")] Hocky hocky)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hocky);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hocky);
        }

        // GET: Admin/Hockies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FindAsync(id);
            if (hocky == null) return NotFound();
            return View(hocky);
        }

        // POST: Admin/Hockies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaHk,NamHoc,NgayBatDau,NgayKetThuc")] Hocky hocky)
        {
            if (id != hocky.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hocky);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HockyExists(hocky.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(hocky);
        }

        // GET: Admin/Hockies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hocky = await _context.Hockies.FirstOrDefaultAsync(m => m.Id == id);
            if (hocky == null) return NotFound();

            return View(hocky);
        }

        // POST: Admin/Hockies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var hocky = await _context.Hockies.FindAsync(id);
            if (hocky != null)
            {
                _context.Hockies.Remove(hocky);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HockyExists(int? id)
        {
            return _context.Hockies.Any(e => e.Id == id);
        }
    }
}