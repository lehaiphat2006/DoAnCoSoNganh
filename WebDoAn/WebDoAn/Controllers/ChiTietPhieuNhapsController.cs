using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro XEM; them/sua/xoa dong nhap: Nhan vien kho, va chi khi phieu o trang thai Nhap.
    [Authorize]
    public class ChiTietPhieuNhapsController : Controller
    {
        private const string QuyenSua = VaiTro.NhanVienKho;

        private readonly AppDbContext _context;
        public ChiTietPhieuNhapsController(AppDbContext context) { _context = context; }

        // Dropdown: cac dong cua don mua (cua phieu nay) con hang chua nhan
        private void NapDanhSach(PhieuNhap pn)
        {
            var ds = _context.ChiTietDonMua_DS()
                .Where(c => c.MaDonMua == pn.MaDonMua && c.SoLuongDat > c.SoLuongDaNhan)
                .Select(c => new { c.MaChiTietDonMua, Ten = $"{c.SanPham?.TenSanPham} (đặt {c.SoLuongDat}, đã nhận {c.SoLuongDaNhan})" });
            ViewBag.DongDonMuas = new SelectList(ds, "MaChiTietDonMua", "Ten");
            ViewBag.PhieuNhap = pn;
        }

        private IActionResult VePhieu(int maPhieuNhap) =>
            RedirectToAction("Details", "PhieuNhaps", new { id = maPhieuNhap });

        // GET: ChiTietPhieuNhaps?maPhieuNhap=3
        public IActionResult Index(int? maPhieuNhap)
        {
            var ds = _context.ChiTietPhieuNhap_DS();
            if (maPhieuNhap != null) ds = ds.Where(c => c.MaPhieuNhap == maPhieuNhap.Value).ToList();
            ViewBag.MaPhieuNhap = maPhieuNhap;
            return View(ds);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietPhieuNhap_CT(id.Value);
            return ct == null ? NotFound() : View(ct);
        }

        // GET: ChiTietPhieuNhaps/Create?maPhieuNhap=3
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create(int? maPhieuNhap)
        {
            if (maPhieuNhap == null) return NotFound();
            var pn = _context.PhieuNhap_CT(maPhieuNhap.Value);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ thêm dòng vào phiếu nhập ở trạng thái Nháp.";
                return VePhieu(pn.MaPhieuNhap);
            }
            NapDanhSach(pn);
            return View(new ChiTietPhieuNhap { MaPhieuNhap = pn.MaPhieuNhap });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("MaPhieuNhap,MaChiTietDonMua,SoLuongNhan")] ChiTietPhieuNhap ct)
        {
            var pn = _context.PhieuNhap_CT(ct.MaPhieuNhap);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ thêm dòng vào phiếu nhập ở trạng thái Nháp.";
                return VePhieu(pn.MaPhieuNhap);
            }

            var dong = _context.ChiTietDonMua_CT(ct.MaChiTietDonMua);
            if (dong == null || dong.MaDonMua != pn.MaDonMua)
            {
                ModelState.AddModelError("MaChiTietDonMua", "Dòng hàng không thuộc đơn mua của phiếu này.");
            }
            else
            {
                int conLai = dong.SoLuongDat - dong.SoLuongDaNhan;
                if (ct.SoLuongNhan <= 0 || ct.SoLuongNhan > conLai)
                    ModelState.AddModelError("SoLuongNhan", $"Số lượng nhận phải từ 1 đến {conLai} (số còn lại của dòng đặt).");
                if (_context.ChiTietPhieuNhap_DS().Any(x => x.MaPhieuNhap == ct.MaPhieuNhap && x.MaChiTietDonMua == ct.MaChiTietDonMua))
                    ModelState.AddModelError("MaChiTietDonMua", "Dòng hàng này đã có trong phiếu. Hãy sửa dòng cũ.");
            }

            if (ModelState.IsValid)
            {
                _context.ChiTietPhieuNhap_Them(ct);
                return VePhieu(ct.MaPhieuNhap);
            }
            NapDanhSach(pn);
            return View(ct);
        }

        // GET: ChiTietPhieuNhaps/Edit/5  (chi sua so luong nhan)
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietPhieuNhap_CT(id.Value);
            if (ct == null) return NotFound();
            if (ct.PhieuNhap != null && ct.PhieuNhap.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa dòng của phiếu nhập ở trạng thái Nháp.";
                return VePhieu(ct.MaPhieuNhap);
            }
            return View(ct);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaChiTietPhieuNhap,SoLuongNhan")] ChiTietPhieuNhap ct)
        {
            if (id != ct.MaChiTietPhieuNhap) return NotFound();
            var goc = _context.ChiTietPhieuNhap_CT(id);
            if (goc == null) return NotFound();
            if (goc.PhieuNhap != null && goc.PhieuNhap.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa dòng của phiếu nhập ở trạng thái Nháp.";
                return VePhieu(goc.MaPhieuNhap);
            }

            var dong = goc.ChiTietDonMua;
            if (dong != null)
            {
                int conLai = dong.SoLuongDat - dong.SoLuongDaNhan;
                if (ct.SoLuongNhan <= 0 || ct.SoLuongNhan > conLai)
                    ModelState.AddModelError("SoLuongNhan", $"Số lượng nhận phải từ 1 đến {conLai} (số còn lại của dòng đặt).");
            }

            goc.SoLuongNhan = ct.SoLuongNhan;
            if (ModelState.IsValid)
            {
                _context.ChiTietPhieuNhap_Sua(goc);
                return VePhieu(goc.MaPhieuNhap);
            }
            return View(goc);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var ct = _context.ChiTietPhieuNhap_CT(id.Value);
            if (ct == null) return NotFound();
            if (ct.PhieuNhap != null && ct.PhieuNhap.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa dòng của phiếu nhập ở trạng thái Nháp.";
                return VePhieu(ct.MaPhieuNhap);
            }
            return View(ct);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            var ct = _context.ChiTietPhieuNhap_CT(id);
            if (ct == null) return RedirectToAction(nameof(Index));
            int maPhieu = ct.MaPhieuNhap;
            if (ct.PhieuNhap != null && ct.PhieuNhap.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa dòng của phiếu nhập ở trạng thái Nháp.";
                return VePhieu(maPhieu);
            }
            try { _context.ChiTietPhieuNhap_Xoa(new ChiTietPhieuNhap { MaChiTietPhieuNhap = id }); }
            catch (Microsoft.Data.SqlClient.SqlException ex) { TempData["Loi"] = ex.Message; }
            return VePhieu(maPhieu);
        }
    }
}
