using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SinhviensController : Controller
    {
        private readonly QlUniversityContext _context;

        public SinhviensController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Sinhviens
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách SV kèm thông tin Lớp và Tài khoản
            var sinhviens = _context.Sinhviens.Include(s => s.Lop).Include(s => s.TaiKhoan);
            return View(await sinhviens.ToListAsync());
        }

        // GET: Admin/Sinhviens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens
                .Include(s => s.Lop)
                    .ThenInclude(l => l.Khoa) // Lấy luôn thông tin Khoa từ Lớp
                .Include(s => s.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Create
        public IActionResult Create()
        {
            // Đổ danh sách Lớp ra dropdown
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop");
            return View();
        }

        // POST: Admin/Sinhviens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MaSv,TenSv,NgaySinhSv,GtSv,SdtSv,EmailSv,DiaChiSv,LopId")] Sinhvien sinhvien, string TenDangNhap)
        {
            if (ModelState.IsValid)
            {
                // 1. Kiểm tra trùng lặp tên đăng nhập
                var tkTonTai = await _context.Taikhoans.AnyAsync(t => t.TenDangNhap == TenDangNhap);
                if (tkTonTai)
                {
                    ModelState.AddModelError("", "Tên đăng nhập này đã tồn tại! Vui lòng chọn tên khác.");
                    ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
                    return View(sinhvien);
                }

                // 2. Tạo đối tượng Tài Khoản mới cho Sinh Viên
                Taikhoan tkMoi = new Taikhoan
                {
                    TenDangNhap = TenDangNhap,
                    MatKhau = "123456", // Mật khẩu mặc định
                    VaiTro = "SinhVien", // Cố định vai trò
                    TrangThaiTk = true,
                    GmailTk = sinhvien.EmailSv
                };

                _context.Taikhoans.Add(tkMoi);
                await _context.SaveChangesAsync();

                // 3. Gán Id tài khoản vừa tạo cho sinh viên
                sinhvien.TaiKhoanId = tkMoi.Id;

                // 4. Lưu thông tin Sinh viên
                _context.Sinhviens.Add(sinhvien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens.Include(s => s.TaiKhoan).FirstOrDefaultAsync(s => s.Id == id);
            if (sinhvien == null) return NotFound();

            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // POST: Admin/Sinhviens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaSv,TenSv,NgaySinhSv,GtSv,SdtSv,EmailSv,DiaChiSv,LopId,TaiKhoanId")] Sinhvien sinhvien)
        {
            if (id != sinhvien.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sinhvien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SinhvienExists(sinhvien.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.LopId = new SelectList(_context.Lophocs, "Id", "TenLop", sinhvien.LopId);
            return View(sinhvien);
        }

        // GET: Admin/Sinhviens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sinhvien = await _context.Sinhviens
                .Include(s => s.Lop)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sinhvien == null) return NotFound();

            return View(sinhvien);
        }

        // POST: Admin/Sinhviens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var sinhvien = await _context.Sinhviens.FindAsync(id);
            if (sinhvien != null)
            {
                _context.Sinhviens.Remove(sinhvien);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SinhvienExists(int? id)
        {
            return _context.Sinhviens.Any(e => e.Id == id);
        }
    }
}