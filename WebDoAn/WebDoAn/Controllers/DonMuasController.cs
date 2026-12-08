using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro da dang nhap duoc XEM. Lap/sua/xoa/gui duyet: Quan tri vien + Nhan vien mua hang.
    // Duyet va huy: Quan ly cua hang.
    [Authorize]
    public class DonMuasController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;
        private const string QuyenDuyet = VaiTro.QuanLyCuaHang;

        private readonly AppDbContext _context;
        public DonMuasController(AppDbContext context) { _context = context; }

        private byte NguoiHienTai() => byte.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private void NapDanhSach(int? maDangDung = null)
        {
            var ds = _context.NhaCungCap_DS()
                .Where(n => n.TrangThai == "Đang hợp tác" || n.MaNhaCungCap == maDangDung);
            ViewBag.NhaCungCaps = new SelectList(ds, "MaNhaCungCap", "TenNhaCungCap");
        }

        private void KiemTraNgay(DonMua don)
        {
            if (don.NgayDuKienGiao != null && don.NgayDuKienGiao.Value.Date < don.NgayLap.Date)
                ModelState.AddModelError("NgayDuKienGiao", "Ngày dự kiến giao phải từ ngày lập trở đi.");
        }

        // GET: DonMuas
        public IActionResult Index()
        {
            return View(_context.DonMua_DS());
        }

        // GET: DonMuas/Details/5  (kem cac dong san pham cua don)
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var don = _context.DonMua_CT(id.Value);
            if (don == null) return NotFound();
            ViewBag.ChiTiet = _context.ChiTietDonMua_DS().Where(c => c.MaDonMua == id.Value).ToList();
            ViewBag.CongNo = CongNoService.TheoDon(_context, maDonMua: id.Value).FirstOrDefault();

            return View(don);
        }

        // GET: DonMuas/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            NapDanhSach();
            return View(new DonMua { NgayLap = DateTime.Today });
        }

        // POST: DonMuas/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("NgayLap,NgayDuKienGiao,MaNhaCungCap")] DonMua don)
        {
            don.TrangThai = "Nháp";               // don moi luon la Nhap
            don.TongTien = 0;                     // tong tien tinh tu cac dong chi tiet
            don.MaNguoiLap = NguoiHienTai();      // nguoi dang dang nhap
            ModelState.Remove("TrangThai");
            KiemTraNgay(don);

            if (ModelState.IsValid)
            {
                _context.DonMua_Them(don);
                TempData["ThanhCong"] = "Đã tạo đơn mua (trạng thái Nháp). Hãy thêm các sản phẩm vào đơn.";
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach(don.MaNhaCungCap);
            return View(don);
        }

        // GET: DonMuas/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var don = _context.DonMua_CT(id.Value);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa được đơn mua ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            NapDanhSach(don.MaNhaCungCap);
            return View(don);
        }

        // POST: DonMuas/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaDonMua,NgayLap,NgayDuKienGiao,MaNhaCungCap")] DonMua don)
        {
            if (id != don.MaDonMua) return NotFound();
            var goc = _context.DonMua_CT(id);
            if (goc == null) return NotFound();
            if (goc.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa được đơn mua ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ModelState.Remove("TrangThai");
            KiemTraNgay(don);
            if (ModelState.IsValid)
            {
                goc.NgayLap = don.NgayLap;                  // chi doi 3 truong nay;
                goc.NgayDuKienGiao = don.NgayDuKienGiao;    // trang thai, tong tien, nguoi lap giu nguyen
                goc.MaNhaCungCap = don.MaNhaCungCap;
                _context.DonMua_Sua(goc);
                return RedirectToAction(nameof(Details), new { id });
            }
            NapDanhSach(don.MaNhaCungCap);
            return View(don);
        }

        // GET: DonMuas/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var don = _context.DonMua_CT(id.Value);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa được đơn mua ở trạng thái Nháp. Đơn đã gửi duyệt thì hãy Hủy.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(don);
        }

        // POST: DonMuas/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            var don = _context.DonMua_CT(id);
            if (don == null) return RedirectToAction(nameof(Index));
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa được đơn mua ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            try
            {
                _context.DonMua_Xoa(new DonMua { MaDonMua = id });
                TempData["ThanhCong"] = "Đã xóa đơn mua.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Loi"] = ex.Message + " Hãy xóa các dòng sản phẩm của đơn trước.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- Chuyen trang thai ----------
        private IActionResult DoiTrangThai(int id, string[] tuTrangThai, string den, string thongBao)
        {
            var don = _context.DonMua_CT(id);
            if (don == null) return NotFound();
            if (!tuTrangThai.Contains(don.TrangThai))
            {
                TempData["Loi"] = $"Không thể chuyển đơn từ \"{don.TrangThai}\" sang \"{den}\".";
                return RedirectToAction(nameof(Details), new { id });
            }
            don.TrangThai = den;
            _context.DonMua_Sua(don);
            TempData["ThanhCong"] = thongBao;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult GuiDuyet(int id)
        {
            if (!_context.ChiTietDonMua_DS().Any(c => c.MaDonMua == id))
            {
                TempData["Loi"] = "Đơn mua chưa có sản phẩm nào, không thể gửi duyệt.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return DoiTrangThai(id, new[] { "Nháp" }, "Chờ duyệt", "Đã gửi đơn đi duyệt.");
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenDuyet)]
        public IActionResult Duyet(int id)
        {
            return DoiTrangThai(id, new[] { "Chờ duyệt" }, "Đã duyệt", "Đã duyệt đơn mua.");
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenDuyet)]
        //public IActionResult Huy(int id)
        //{
        //    return DoiTrangThai(id, new[] { "Nháp", "Chờ duyệt", "Đã duyệt" }, "Đã hủy", "Đã hủy đơn mua.");
        //}
        public IActionResult TraLai(int id)
        {
            return DoiTrangThai(id, new[] { "Chờ duyệt" }, "Nháp", "Đã trả đơn về trạng thái Nháp để nhân viên mua hàng chỉnh sửa.");
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenDuyet)]
        public IActionResult Huy(int id)
        {
            if (_context.PhieuNhap_DS().Any(p => p.MaDonMua == id && p.TrangThai == "Đã xác nhận"))
            {
                TempData["Loi"] = "Không thể hủy đơn đã có phiếu nhập được xác nhận.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return DoiTrangThai(id, new[] { "Nháp", "Chờ duyệt", "Đã duyệt" }, "Đã hủy", "Đã hủy đơn mua.");
        }
    }
}