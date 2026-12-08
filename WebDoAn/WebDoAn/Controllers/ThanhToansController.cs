using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro da dang nhap XEM; ghi, sua, xoa thanh toan: Quan tri vien + Nhan vien mua hang.
    [Authorize]
    public class ThanhToansController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang + "," + VaiTro.QuanLyCuaHang;

        private readonly AppDbContext _context;
        public ThanhToansController(AppDbContext context) { _context = context; }

        private byte NguoiHienTai() => byte.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Chi tra tien cho don da duyet tro len (khong phai Nhap, Cho duyet, Da huy)
        private void NapDanhSach(int? maDangDung = null)
        {
            string[] hopLe = { "Đã duyệt", "Đang nhận hàng", "Hoàn tất" };
            var ds = _context.DonMua_DS()
                .Where(d => hopLe.Contains(d.TrangThai) || d.MaDonMua == maDangDung)
                .Select(d => new { d.MaDonMua, Ten = $"Đơn #{d.MaDonMua} - {d.NhaCungCap?.TenNhaCungCap} (tổng {d.TongTien:N0})" });
            ViewBag.DonMuas = new SelectList(ds, "MaDonMua", "Ten");
        }

        private void KiemTra(ThanhToan tt, int? boQuaMaThanhToan = null)
        {
            if (tt.SoTien <= 0) ModelState.AddModelError("SoTien", "Số tiền phải lớn hơn 0.");
            else if (tt.MaDonMua > 0)
            {
                decimal giaTriDaNhan = _context.ChiTietDonMua_DS()
                    .Where(c => c.MaDonMua == tt.MaDonMua).Sum(c => c.SoLuongDaNhan * c.DonGia);
                decimal daTra = _context.ThanhToan_DS()
                    .Where(p => p.MaDonMua == tt.MaDonMua && p.MaThanhToan != boQuaMaThanhToan).Sum(p => p.SoTien);
                if (daTra + tt.SoTien > giaTriDaNhan)
                    ModelState.AddModelError("SoTien",
                        $"Vượt giá trị hàng đã nhận. Hàng đã nhận: {giaTriDaNhan:N0}, đã trả: {daTra:N0}, còn được trả tối đa: {Math.Max(0, giaTriDaNhan - daTra):N0}.");
            }
            if (!LuaChon.HinhThucThanhToan.Contains(tt.HinhThuc ?? ""))
                ModelState.AddModelError("HinhThuc", "Hình thức thanh toán không hợp lệ.");
        }

        public IActionResult Index()
        {
            return View(_context.ThanhToan_DS());
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var tt = _context.ThanhToan_CT(id.Value);
            return tt == null ? NotFound() : View(tt);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            NapDanhSach();
            return View(new ThanhToan { NgayTra = DateTime.Today, HinhThuc = "Chuyển khoản" });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("NgayTra,SoTien,HinhThuc,GhiChu,MaDonMua")] ThanhToan tt)
        {
            tt.MaNguoiGhi = NguoiHienTai();
            KiemTra(tt);
            if (ModelState.IsValid)
            {
                _context.ThanhToan_Them(tt);
                TempData["ThanhCong"] = "Đã ghi nhận thanh toán.";
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach(tt.MaDonMua);
            return View(tt);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var tt = _context.ThanhToan_CT(id.Value);
            if (tt == null) return NotFound();
            NapDanhSach(tt.MaDonMua);
            return View(tt);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaThanhToan,NgayTra,SoTien,HinhThuc,GhiChu,MaDonMua")] ThanhToan tt)
        {
            if (id != tt.MaThanhToan) return NotFound();
            var goc = _context.ThanhToan_CT(id);
            if (goc == null) return NotFound();

            //KiemTra(tt);
            KiemTra(tt, tt.MaThanhToan);
            if (ModelState.IsValid)
            {
                goc.NgayTra = tt.NgayTra;               // nguoi ghi giu nguyen
                goc.SoTien = tt.SoTien;
                goc.HinhThuc = tt.HinhThuc;
                goc.GhiChu = tt.GhiChu;
                goc.MaDonMua = tt.MaDonMua;
                _context.ThanhToan_Sua(goc);
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach(tt.MaDonMua);
            return View(tt);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var tt = _context.ThanhToan_CT(id.Value);
            return tt == null ? NotFound() : View(tt);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _context.ThanhToan_Xoa(new ThanhToan { MaThanhToan = id });
                TempData["ThanhCong"] = "Đã xóa khoản thanh toán.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Loi"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
