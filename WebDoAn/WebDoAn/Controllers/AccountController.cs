using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        public AccountController(AppDbContext context) { _context = context; }

        // ---------- Dang nhap ----------
        [HttpGet, AllowAnonymous]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new DangNhapViewModel());
        }

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel vm, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(vm);

            // Nhap ten dang nhap HOAC email deu duoc
            var user = TaiKhoanService.TimTheoDinhDanh(_context, vm.TenDangNhap);
            if (user == null || !MatKhau.KiemTra(vm.MatKhau, user.MatKhauMaHoa))
            {
                ModelState.AddModelError("", "Sai tên đăng nhập/email hoặc mật khẩu.");
                return View(vm);
            }
            if (!user.KichHoat)
            {
                ModelState.AddModelError("", "Tài khoản chưa được kích hoạt hoặc đã bị khóa. Hãy liên hệ Quản trị viên.");
                return View(vm);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim(ClaimTypes.Role, user.VaiTro)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        // ---------- Dang ky ----------
        [HttpGet, AllowAnonymous]
        public IActionResult DangKy() => View(new DangKyViewModel());

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public IActionResult DangKy(DangKyViewModel vm)
        {
            // Chan truong hop sua HTML de tu chon vai tro Quan tri vien
            if (!VaiTro.DuocDangKy.Contains(vm.VaiTro))
                ModelState.AddModelError("VaiTro", "Vai trò không hợp lệ.");

            vm.TenDangNhap = vm.TenDangNhap.Trim();
            vm.Email = TaiKhoanService.ChuanHoaEmail(vm.Email);
            vm.SoDienThoai = (vm.SoDienThoai ?? "").Trim();

            if (ModelState.IsValid)
            {
                if (_context.NguoiDung_TheoTen(vm.TenDangNhap) != null)
                    ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã có người dùng.");
                if (TaiKhoanService.EmailDaCo(_context, vm.Email))
                    ModelState.AddModelError("Email", "Email này đã được đăng ký cho tài khoản khác.");
                if (TaiKhoanService.SoDienThoaiDaCo(_context, vm.SoDienThoai))
                    ModelState.AddModelError("SoDienThoai", "Số điện thoại này đã được đăng ký cho tài khoản khác.");
            }

            if (!ModelState.IsValid) return View(vm);

            var nd = new NguoiDung
            {
                TenDangNhap = vm.TenDangNhap,
                MatKhauMaHoa = MatKhau.MaHoa(vm.MatKhau),
                HoTen = vm.HoTen.Trim(),
                SoDienThoai = vm.SoDienThoai,
                Email = vm.Email,
                VaiTro = vm.VaiTro,
                KichHoat = false            // cho Quan tri vien duyet
            };
            try
            {
                _context.NguoiDung_Them(nd);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // Chi xay ra khi hai nguoi dang ky cung luc va CSDL co index duy nhat
                ModelState.AddModelError("", "Tên đăng nhập, email hoặc số điện thoại đã có người dùng.");
                return View(vm);
            }

            TempData["ThanhCong"] = "Đăng ký thành công. Tài khoản đang chờ Quản trị viên kích hoạt.";
            return RedirectToAction("DangNhap");
        }

        // ---------- Dang xuat ----------
        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("DangNhap");
        }

        // ---------- Khong du quyen ----------
        [AllowAnonymous]
        public IActionResult TuChoi() => View();

        // ---------- Doi mat khau (nguoi dung tu doi) ----------
        [HttpGet, Authorize]
        public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            byte ma = byte.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = _context.NguoiDung_CT(ma);
            if (user == null) return RedirectToAction("DangNhap");

            if (!MatKhau.KiemTra(vm.MatKhauCu, user.MatKhauMaHoa))
            {
                ModelState.AddModelError("MatKhauCu", "Mật khẩu hiện tại không đúng.");
                return View(vm);
            }
            if (vm.MatKhauMoi == vm.MatKhauCu)
            {
                ModelState.AddModelError("MatKhauMoi", "Mật khẩu mới phải khác mật khẩu hiện tại.");
                return View(vm);
            }

            _context.NguoiDung_DoiMatKhau(ma, MatKhau.MaHoa(vm.MatKhauMoi));
            //TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
            //return RedirectToAction("Index", "Home");
            // Đăng xuất để người dùng đăng nhập lại bằng mật khẩu mới
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["ThanhCong"] = "Đổi mật khẩu thành công. Hãy đăng nhập lại bằng mật khẩu mới.";
            return RedirectToAction("DangNhap");
        }

        // ---------- Quen mat khau ----------
        [HttpGet, AllowAnonymous]
        public IActionResult QuenMatKhau() => View(new QuenMatKhauViewModel());

        [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
        public IActionResult QuenMatKhau(QuenMatKhauViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            // Xac minh chi bang so dien thoai da dang ky (theo yeu cau).
            // Luu y: khong co OTP nen ai biet SDT cua nguoi khac deu dat lai duoc mat khau cua ho.
            var user = TaiKhoanService.TimTheoSoDienThoai(_context, vm.SoDienThoai);
            if (user == null)
            {
                ModelState.AddModelError("SoDienThoai", "Số điện thoại này chưa được đăng ký trong hệ thống.");
                return View(vm);
            }

            _context.NguoiDung_DoiMatKhau(user.MaNguoiDung, MatKhau.MaHoa(vm.MatKhauMoi));
            TempData["ThanhCong"] = "Đặt lại mật khẩu thành công. Hãy đăng nhập bằng mật khẩu mới.";
            return RedirectToAction("DangNhap");
        }
    }
}
