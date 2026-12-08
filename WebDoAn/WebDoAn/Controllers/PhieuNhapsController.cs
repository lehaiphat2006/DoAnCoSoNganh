using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro XEM; lap/sua/xoa phieu nhap: Nhan vien kho. Chi sua/xoa khi phieu o trang thai Nhap.
    // (Xac nhan phieu - tang ton kho - se lam o vong sau, vi can giao dich cap nhat nhieu bang.)
    [Authorize]
    public class PhieuNhapsController : Controller
    {
        private const string QuyenSua = VaiTro.NhanVienKho;

        private readonly AppDbContext _context;
        public PhieuNhapsController(AppDbContext context) { _context = context; }

        private byte NguoiHienTai() => byte.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Chi cac don da duyet / dang nhan hang moi lap duoc phieu nhap
        private void NapDanhSach(int? maDangDung = null)
        {
            var ds = _context.DonMua_DS()
                .Where(d => d.TrangThai == "Đã duyệt" || d.TrangThai == "Đang nhận hàng" || d.MaDonMua == maDangDung)
                .Select(d => new { d.MaDonMua, Ten = $"Đơn #{d.MaDonMua} - {d.NhaCungCap?.TenNhaCungCap} ({d.TrangThai})" });
            ViewBag.DonMuas = new SelectList(ds, "MaDonMua", "Ten");
        }

        public IActionResult Index()
        {
            return View(_context.PhieuNhap_DS());
        }

        // Details: kem cac dong nhap cua phieu
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var pn = _context.PhieuNhap_CT(id.Value);
            if (pn == null) return NotFound();
            ViewBag.ChiTiet = _context.ChiTietPhieuNhap_DS().Where(c => c.MaPhieuNhap == id.Value).ToList();
            return View(pn);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            NapDanhSach();
            return View(new PhieuNhap { NgayNhan = DateTime.Today });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("NgayNhan,MaDonMua")] PhieuNhap pn)
        {
            pn.TrangThai = "Nháp";
            pn.MaNguoiNhan = NguoiHienTai();
            ModelState.Remove("TrangThai");

            var don = _context.DonMua_CT(pn.MaDonMua);
            if (don == null || (don.TrangThai != "Đã duyệt" && don.TrangThai != "Đang nhận hàng"))
                ModelState.AddModelError("MaDonMua", "Chỉ lập phiếu nhập cho đơn mua đã duyệt hoặc đang nhận hàng.");

            if (ModelState.IsValid)
            {
                _context.PhieuNhap_Them(pn);
                TempData["ThanhCong"] = "Đã tạo phiếu nhập (Nháp). Mở phiếu để thêm các dòng hàng nhận.";
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach(pn.MaDonMua);
            return View(pn);
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var pn = _context.PhieuNhap_CT(id.Value);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa được phiếu nhập ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(pn);
        }

        // Chi sua ngay nhan (don mua cua phieu khong doi)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaPhieuNhap,NgayNhan")] PhieuNhap pn)
        {
            if (id != pn.MaPhieuNhap) return NotFound();
            var goc = _context.PhieuNhap_CT(id);
            if (goc == null) return NotFound();
            if (goc.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ sửa được phiếu nhập ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ModelState.Remove("TrangThai");
            goc.NgayNhan = pn.NgayNhan;
            if (ModelState.IsValid)
            {
                _context.PhieuNhap_Sua(goc);
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(goc);
        }

        // Xac nhan phieu nhap: cong ton kho, cap nhat so luong da nhan va trang thai don (trong 1 giao dich)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult XacNhan(int id)
        {
            var pn = _context.PhieuNhap_CT(id);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xác nhận được phiếu nhập ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            try
            {
                _context.PhieuNhap_XacNhan(id);
                TempData["ThanhCong"] = "Đã xác nhận phiếu nhập, tồn kho và đơn mua đã được cập nhật.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Loi"] = ex.Message;   // thu tuc bao loi tieng Viet
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // Huy phieu nhap (chi khi con Nhap)
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Huy(int id)
        {
            var pn = _context.PhieuNhap_CT(id);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ hủy được phiếu nhập ở trạng thái Nháp. Phiếu đã xác nhận không được hủy.";
                return RedirectToAction(nameof(Details), new { id });
            }
            pn.TrangThai = "Đã hủy";
            _context.PhieuNhap_Sua(pn);
            TempData["ThanhCong"] = "Đã hủy phiếu nhập.";
            return RedirectToAction(nameof(Details), new { id });
        }

        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var pn = _context.PhieuNhap_CT(id.Value);
            if (pn == null) return NotFound();
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa được phiếu nhập ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(pn);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            var pn = _context.PhieuNhap_CT(id);
            if (pn == null) return RedirectToAction(nameof(Index));
            if (pn.TrangThai != "Nháp")
            {
                TempData["Loi"] = "Chỉ xóa được phiếu nhập ở trạng thái Nháp.";
                return RedirectToAction(nameof(Details), new { id });
            }
            try
            {
                _context.PhieuNhap_Xoa(new PhieuNhap { MaPhieuNhap = id });
                TempData["ThanhCong"] = "Đã xóa phiếu nhập.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                TempData["Loi"] = ex.Message + " Hãy xóa các dòng hàng của phiếu trước.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
