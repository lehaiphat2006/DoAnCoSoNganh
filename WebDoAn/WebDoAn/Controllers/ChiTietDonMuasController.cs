
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro XEM; them/sua/xoa dong: Quan tri vien + Nhan vien mua hang, va chi khi don o trang thai Nhap.
    [Authorize]
    public class ChiTietDonMuasController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;
        public ChiTietDonMuasController(AppDbContext context) { _context = context; }

        private void NapDanhSach(DonMua don, int? maSanPhamDangDung = null)
        {
            var ds = _context.SanPham_DS()
                .Where(s => s.TrangThai == "Đang kinh doanh" || s.MaSanPham == maSanPhamDangDung);
            ViewBag.SanPhams = new SelectList(ds, "MaSanPham", "TenSanPham");
            ViewBag.DonMua = don;
        }

        // Cap nhat tong tien cua don = tong thanh tien cac dong
        private void CapNhatTongTien(int maDonMua)
        {
            var don = _context.DonMua_CT(maDonMua);
            if (don == null) return;
            don.TongTien = _context.ChiTietDonMua_DS().Where(c => c.MaDonMua == maDonMua).Sum(c => c.ThanhTien);
            _context.DonMua_Sua(don);
        }

        private IActionResult VeDon(int maDonMua) =>
            RedirectToAction("Details", "DonMuas", new { id = maDonMua });

        // GET: ChiTietDonMuas?maDonMua=5
        public IActionResult Index(int? maDonMua)
        {
            var ds = _context.ChiTietDonMua_DS();
            if (maDonMua != null) ds = ds.Where(c => c.MaDonMua == maDonMua.Value).ToList();
            ViewBag.MaDonMua = maDonMua;
            return View(ds);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietDonMua_CT(id.Value);
            return ct == null ? NotFound() : View(ct);
        }

        // GET: ChiTietDonMuas/Create?maDonMua=5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create(int? maDonMua)
        {
            if (maDonMua == null) return NotFound();
            var don = _context.DonMua_CT(maDonMua.Value);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ thêm sản phẩm vào đơn mua ở trạng thái Nháp.";
                return VeDon(don.MaDonMua);
            }
            NapDanhSach(don);
            return View(new ChiTietDonMua { MaDonMua = don.MaDonMua });
        }

        // POST: ChiTietDonMuas/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("MaDonMua,MaSanPham,SoLuongDat,DonGia")] ChiTietDonMua ct)
        {
            var don = _context.DonMua_CT(ct.MaDonMua);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ thêm sản phẩm vào đơn mua ở trạng thái Nháp.";
                return VeDon(don.MaDonMua);
            }

            if (ct.SoLuongDat <= 0) ModelState.AddModelError("SoLuongDat", "Số lượng đặt phải lớn hơn 0.");
            if (ct.DonGia < 0) ModelState.AddModelError("DonGia", "Đơn giá không được âm.");
            if (_context.ChiTietDonMua_DS().Any(c => c.MaDonMua == ct.MaDonMua && c.MaSanPham == ct.MaSanPham))
                ModelState.AddModelError("MaSanPham", "Sản phẩm này đã có trong đơn. Hãy sửa dòng cũ.");

            if (ModelState.IsValid)
            {
                ct.SoLuongDaNhan = 0;
                _context.ChiTietDonMua_Them(ct);      // thu tuc tu tinh ThanhTien
                CapNhatTongTien(ct.MaDonMua);
                return VeDon(ct.MaDonMua);
            }
            NapDanhSach(don);
            return View(ct);
        }

        // GET: ChiTietDonMuas/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietDonMua_CT(id.Value);
            if (ct == null) return NotFound();
            var don = _context.DonMua_CT(ct.MaDonMua);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa dòng của đơn mua ở trạng thái Nháp.";
                return VeDon(don.MaDonMua);
            }
            NapDanhSach(don, ct.MaSanPham);
            return View(ct);
        }

        // POST: ChiTietDonMuas/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaChiTietDonMua,MaSanPham,SoLuongDat,DonGia")] ChiTietDonMua ct)
        {
            if (id != ct.MaChiTietDonMua) return NotFound();
            var goc = _context.ChiTietDonMua_CT(id);
            if (goc == null) return NotFound();
            var don = _context.DonMua_CT(goc.MaDonMua);
            if (don == null) return NotFound();
            if (don.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa dòng của đơn mua ở trạng thái Nháp.";
                return VeDon(don.MaDonMua);
            }

            if (ct.SoLuongDat <= 0) ModelState.AddModelError("SoLuongDat", "Số lượng đặt phải lớn hơn 0.");
            if (ct.DonGia < 0) ModelState.AddModelError("DonGia", "Đơn giá không được âm.");
            if (_context.ChiTietDonMua_DS().Any(c => c.MaDonMua == goc.MaDonMua && c.MaSanPham == ct.MaSanPham && c.MaChiTietDonMua != id))
                ModelState.AddModelError("MaSanPham", "Sản phẩm này đã có ở một dòng khác trong đơn.");

            if (ModelState.IsValid)
            {
                goc.MaSanPham = ct.MaSanPham;
                goc.SoLuongDat = ct.SoLuongDat;
                goc.DonGia = ct.DonGia;
                _context.ChiTietDonMua_Sua(goc);      // thu tuc tu tinh lai ThanhTien
                CapNhatTongTien(goc.MaDonMua);
                return VeDon(goc.MaDonMua);
            }
            goc.MaSanPham = ct.MaSanPham;
            goc.SoLuongDat = ct.SoLuongDat;
            goc.DonGia = ct.DonGia;
            NapDanhSach(don, goc.MaSanPham);
            return View(goc);
        }

        // GET: ChiTietDonMuas/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietDonMua_CT(id.Value);
            if (ct == null) return NotFound();
            if (ct.DonMua != null && ct.DonMua.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa dòng của đơn mua ở trạng thái Nháp.";
                return VeDon(ct.MaDonMua);
            }
            return View(ct);
        }

        // POST: ChiTietDonMuas/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            var ct = _context.ChiTietDonMua_CT(id);
            if (ct == null) return RedirectToAction(nameof(Index));
            int maDon = ct.MaDonMua;
            if (ct.DonMua != null && ct.DonMua.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa dòng của đơn mua ở trạng thái Nháp.";
                return VeDon(maDon);
            }
            try
            {
                _context.ChiTietDonMua_Xoa(new ChiTietDonMua { MaChiTietDonMua = id });
                CapNhatTongTien(maDon);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Loi"] = ex.Message;
            }
            return VeDon(maDon);
        }
    }
}

