using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Do_AN_QL_TRUONG_HOC.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Do_AN_QL_TRUONG_HOC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class GiangviensController : Controller
    {
        private readonly QlUniversityContext _context;

        public GiangviensController(QlUniversityContext context)
        {
            _context = context;
        }

        // GET: Admin/Giangviens
        public async Task<IActionResult> Index()
        {
            var giangviens = _context.Giangviens.Include(g => g.Khoa).Include(g => g.TaiKhoan);
            return View(await giangviens.ToListAsync());
        }

        // GET: Admin/Giangviens/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens
                .Include(g => g.Khoa)
                .Include(g => g.TaiKhoan)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (giangvien == null) return NotFound();

            return View(giangvien);
        }

        // GET: Admin/Giangviens/Create
        public IActionResult Create()
        {
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa");
            return View();
        }

        // POST: Admin/Giangviens/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Thêm tham số TenDangNhap vào hàm để lấy giá trị từ View
        public async Task<IActionResult> Create([Bind("Id,MaGv,TenGv,NgaySinhGv,EmailGv,SdtGv,GtGv,DiaChiGv,KhoaId")] Giangvien giangvien, string TenDangNhap)
        {
            if (ModelState.IsValid)
            {
                // 1. Kiểm tra xem tên đăng nhập này đã có ai dùng chưa
                var tkTonTai = await _context.Taikhoans.AnyAsync(t => t.TenDangNhap == TenDangNhap);
                if (tkTonTai)
                {
                    ModelState.AddModelError("", "Tên đăng nhập này đã tồn tại trong hệ thống! Vui lòng chọn tên khác.");
                    ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
                    return View(giangvien);
                }

                // 2. Tạo đối tượng Tài Khoản mới
                Taikhoan tkMoi = new Taikhoan
                {
                    TenDangNhap = TenDangNhap,
                    MatKhau = "123456", // Mật khẩu mặc định
                    VaiTro = "GiangVien", // Cố định vai trò là giảng viên
                    TrangThaiTk = true, // Kích hoạt ngay
                    GmailTk = giangvien.EmailGv
                };

                // Lưu tài khoản vào DB để nó sinh ra Id
                _context.Taikhoans.Add(tkMoi);
                await _context.SaveChangesAsync();

                // 3. Lấy Id của tài khoản vừa tạo gán vào cho Giảng viên
                giangvien.TaiKhoanId = tkMoi.Id;

                // 4. Lưu thông tin Giảng viên vào DB
                _context.Giangviens.Add(giangvien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // GET: Admin/Giangviens/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens.Include(g => g.TaiKhoan).FirstOrDefaultAsync(g => g.Id == id);
            if (giangvien == null) return NotFound();

            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // POST: Admin/Giangviens/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,MaGv,TenGv,NgaySinhGv,EmailGv,SdtGv,GtGv,DiaChiGv,KhoaId,TaiKhoanId")] Giangvien giangvien)
        {
            if (id != giangvien.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(giangvien);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GiangvienExists(giangvien.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KhoaId = new SelectList(_context.Khoas, "Id", "TenKhoa", giangvien.KhoaId);
            return View(giangvien);
        }

        // GET: Admin/Giangviens/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var giangvien = await _context.Giangviens
                .Include(g => g.Khoa)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (giangvien == null) return NotFound();

            return View(giangvien);
        }

        // POST: Admin/Giangviens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var giangvien = await _context.Giangviens.FindAsync(id);
            if (giangvien != null)
            {
                _context.Giangviens.Remove(giangvien);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GiangvienExists(int? id)
        {
            return _context.Giangviens.Any(e => e.Id == id);
        }
    }
}