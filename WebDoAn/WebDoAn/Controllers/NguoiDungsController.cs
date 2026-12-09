
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;
// Trang quan ly nguoi dung: chi Quan tri vien
[Authorize(Roles = VaiTro.QuanTriVien)]
public class NguoiDungsController : Controller
{
    private readonly AppDbContext _context;

    public NguoiDungsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: NGUOIDUNGS
    public async Task<IActionResult> Index()
    {
        return View(_context.NguoiDung_DS());
    }

    // GET: NGUOIDUNGS/Details/5
    public async Task<IActionResult> Details(byte? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nguoidung = await _context.NguoiDungs
            .FirstOrDefaultAsync(m => m.MaNguoiDung == id);
        if (nguoidung == null)
        {
            return NotFound();
        }

        return View(nguoidung);
    }

    // GET: NGUOIDUNGS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: NGUOIDUNGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaNguoiDung,TenDangNhap,HoTen,SoDienThoai,Email,VaiTro,KichHoat")] NguoiDung nguoidung, string matKhau)
    {
        ModelState.Remove("MatKhauMaHoa");
        if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
            ModelState.AddModelError("", "Mật khẩu phải có ít nhất 6 ký tự.");
        if (_context.NguoiDung_TheoTen(nguoidung.TenDangNhap?.Trim() ?? "") != null)
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
        nguoidung.Email = TaiKhoanService.ChuanHoaEmail(nguoidung.Email);
        nguoidung.SoDienThoai = (nguoidung.SoDienThoai ?? "").Trim();
        if (nguoidung.TenDangNhap != null && nguoidung.TenDangNhap.Contains('@'))
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập không được chứa ký tự @ (để phân biệt với email khi đăng nhập).");
        if (TaiKhoanService.EmailDaCo(_context, nguoidung.Email))
            ModelState.AddModelError("Email", "Email này đã được dùng cho tài khoản khác.");
        if (TaiKhoanService.SoDienThoaiDaCo(_context, nguoidung.SoDienThoai))
            ModelState.AddModelError("SoDienThoai", "Số điện thoại này đã được dùng cho tài khoản khác.");
        if (ModelState.IsValid)
        {
            //_context.Add(nguoidung);
            //await _context.SaveChangesAsync();
            nguoidung.TenDangNhap = nguoidung.TenDangNhap.Trim();
            nguoidung.MatKhauMaHoa = MatKhau.MaHoa(matKhau);   // tạo giá trị thật
            _context.NguoiDung_Them(nguoidung);
            return RedirectToAction(nameof(Index));
        }
        return View(nguoidung);
    }

    // GET: NGUOIDUNGS/Edit/5
    public async Task<IActionResult> Edit(byte? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nguoidung = await _context.NguoiDungs.FindAsync(id);
        if (nguoidung == null)
        {
            return NotFound();
        }
        return View(nguoidung);
    }

    // POST: NGUOIDUNGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(byte? id, [Bind("MaNguoiDung,TenDangNhap,HoTen,SoDienThoai,Email,VaiTro,KichHoat")] NguoiDung nguoidung)
    //{
    //    if (id != nguoidung.MaNguoiDung)
    //    {
    //        return NotFound();
    //    }
    //    ModelState.Remove("MatKhauMaHoa");
    //    if (ModelState.IsValid)
    //    {
    //        try
    //        {
    //            //_context.Update(nguoidung);
    //            _context.NguoiDung_Sua(nguoidung);
    //            await _context.SaveChangesAsync();
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!NguoiDungExists(nguoidung.MaNguoiDung))
    //            {
    //                return NotFound();
    //            }
    //            else
    //            {
    //                throw;
    //            }
    //        }
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(nguoidung);
    //}
    public async Task<IActionResult> Edit(byte? id, [Bind("MaNguoiDung,TenDangNhap,HoTen,SoDienThoai,Email,VaiTro,KichHoat")] NguoiDung nguoidung)
    {
        if (id != nguoidung.MaNguoiDung)
        {
            return NotFound();
        }
        ModelState.Remove("MatKhauMaHoa");

        // Lấy bản ghi hiện tại trong cơ sở dữ liệu để so sánh
        var hienTai = _context.NguoiDung_CT(nguoidung.MaNguoiDung);
        if (hienTai == null)
        {
            return NotFound();
        }

        // Quản trị viên không được tự khóa mình hoặc tự hạ quyền
        var maDangNhap = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        bool laChinhMinh = maDangNhap == nguoidung.MaNguoiDung.ToString();
        if (laChinhMinh && !nguoidung.KichHoat)
        {
            ModelState.AddModelError("KichHoat", "Bạn không thể tự khóa tài khoản đang đăng nhập.");
        }
        if (laChinhMinh && nguoidung.VaiTro != VaiTro.QuanTriVien)
        {
            ModelState.AddModelError("VaiTro", "Bạn không thể tự đổi vai trò của chính mình.");
        }

        // Không được làm mất Quản trị viên cuối cùng còn hoạt động (khóa hoặc đổi vai trò người khác)
        bool conLaQuanTriHoatDong = hienTai.VaiTro == VaiTro.QuanTriVien && hienTai.KichHoat;
        bool seConLaQuanTriHoatDong = nguoidung.VaiTro == VaiTro.QuanTriVien && nguoidung.KichHoat;
        if (conLaQuanTriHoatDong && !seConLaQuanTriHoatDong &&
            _context.NguoiDungs.Count(n => n.VaiTro == VaiTro.QuanTriVien && n.KichHoat) <= 1)
        {
            ModelState.AddModelError("", "Hệ thống phải còn ít nhất một Quản trị viên đang hoạt động.");
        }

        nguoidung.Email = TaiKhoanService.ChuanHoaEmail(nguoidung.Email);
        nguoidung.SoDienThoai = (nguoidung.SoDienThoai ?? "").Trim();
        if (nguoidung.TenDangNhap != null && nguoidung.TenDangNhap.Contains('@'))
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập không được chứa ký tự @ (để phân biệt với email khi đăng nhập).");
        if (TaiKhoanService.EmailDaCo(_context, nguoidung.Email, nguoidung.MaNguoiDung))
            ModelState.AddModelError("Email", "Email này đã được dùng cho tài khoản khác.");
        if (TaiKhoanService.SoDienThoaiDaCo(_context, nguoidung.SoDienThoai, nguoidung.MaNguoiDung))
            ModelState.AddModelError("SoDienThoai", "Số điện thoại này đã được dùng cho tài khoản khác.");

        if (ModelState.IsValid)
        {
            try
            {
                _context.NguoiDung_Sua(nguoidung);
                TempData["ThanhCong"] = "Đã cập nhật tài khoản.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(nguoidung);
            }
            return RedirectToAction(nameof(Index));
        }
        return View(nguoidung);
    }

    // GET: NGUOIDUNGS/Delete/5
    public async Task<IActionResult> Delete(byte? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nguoidung = await _context.NguoiDungs
            .FirstOrDefaultAsync(m => m.MaNguoiDung == id);
        if (nguoidung == null)
        {
            return NotFound();
        }

        return View(nguoidung);
    }

    // POST: NGUOIDUNGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    //public async Task<IActionResult> DeleteConfirmed(byte? id)
    //{
    //    var nguoidung = await _context.NguoiDungs.FindAsync(id);
    //    if (nguoidung != null)
    //    {
    //        //_context.NguoiDungs.Remove(nguoidung);
    //        _context.NguoiDung_Xoa(nguoidung);
    //    }

    //    await _context.SaveChangesAsync();
    //    return RedirectToAction(nameof(Index));
    //}
    public async Task<IActionResult> DeleteConfirmed(byte? id)
    {
        var nguoidung = await _context.NguoiDungs.FindAsync(id);
        if (nguoidung == null)
            return RedirectToAction(nameof(Index));

        // 1. Không cho tự xóa chính mình
        var maDangNhap = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (maDangNhap == nguoidung.MaNguoiDung.ToString())
        {
            TempData["Loi"] = "Bạn không thể xóa chính tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        // 2. Không cho xóa Quản trị viên cuối cùng
        if (nguoidung.VaiTro == VaiTro.QuanTriVien &&
            _context.NguoiDungs.Count(n => n.VaiTro == VaiTro.QuanTriVien) <= 1)
        {
            TempData["Loi"] = "Không thể xóa Quản trị viên cuối cùng của hệ thống.";
            return RedirectToAction(nameof(Index));
        }

        // 3. Procedure tự chặn nếu tài khoản đã có đơn mua, phiếu nhập hoặc thanh toán
        try
        {
            _context.NguoiDung_Xoa(nguoidung);
            TempData["ThanhCong"] = "Đã xóa tài khoản.";
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            TempData["Loi"] = ex.Message + " Hãy khóa tài khoản (bỏ tích Kích hoạt) thay vì xóa.";
        }
        return RedirectToAction(nameof(Index));
    }
    private bool NguoiDungExists(byte? id)
    {
        return _context.NguoiDungs.Any(e => e.MaNguoiDung == id);
    }

    // ----- Dat lai mat khau (Quan tri vien dat mat khau moi cho nguoi khac) -----
    public IActionResult DatLaiMatKhau(byte? id)
    {
        if (id == null) return NotFound();
        var nd = _context.NguoiDung_CT(id.Value);
        return nd == null ? NotFound() : View(nd);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult DatLaiMatKhau(byte id, string matKhauMoi)
    {
        var nd = _context.NguoiDung_CT(id);
        if (nd == null) return NotFound();
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
        {
            ModelState.AddModelError("", "Mật khẩu mới phải có ít nhất 6 ký tự.");
            return View(nd);
        }
        _context.NguoiDung_DoiMatKhau(id, MatKhau.MaHoa(matKhauMoi));
        TempData["ThanhCong"] = "Đã đặt lại mật khẩu cho " + nd.TenDangNhap + ".";
        return RedirectToAction(nameof(Index));
    }
}
