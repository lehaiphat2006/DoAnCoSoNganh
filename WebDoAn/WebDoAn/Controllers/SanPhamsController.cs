using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi vai tro da dang nhap duoc XEM; chi Quan tri vien va Nhan vien mua hang duoc them/sua/xoa
    [Authorize]
    public class SanPhamsController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;

        public SanPhamsController(AppDbContext context)
        {
            _context = context;
        }

        // Nap 3 dropdown (loai hang, thuong hieu, don vi tinh)
        private void NapDanhSach()
        {
            ViewBag.LoaiHangs_LoaiHang = new SelectList(_context.LoaiHang_DS(), "MaLoaiHang", "TenLoaiHang");
            ViewBag.ThuongHieus_ThuongHieu = new SelectList(_context.ThuongHieu_DS(), "MaThuongHieu", "TenThuongHieu");
            ViewBag.DonViTinhs_DonViTinh = new SelectList(_context.DonViTinh_DS(), "MaDonViTinh", "TenDonViTinh");
        }

        // GET: SanPhams
        public IActionResult Index()
        {
            return View(_context.SanPham_DS());
        }

        // GET: SanPhams/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var sanpham = _context.SanPham_CT(id.Value);   // da dien san LoaiHang, ThuongHieu, DonViTinh
            if (sanpham == null) return NotFound();

            return View(sanpham);
        }

        // GET: SanPhams/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            NapDanhSach();
            return View(new SanPham { TrangThai = "Đang kinh doanh" });
        }

        // POST: SanPhams/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("TenSanPham,MoTa,GiaNhapThamKhao,SoLuongTon,MucTonToiThieu,TrangThai,MaLoaiHang,MaThuongHieu,MaDonViTinh")] SanPham sanpham)
        {
            if (string.IsNullOrEmpty(sanpham.TrangThai))
                sanpham.TrangThai = "Đang kinh doanh";
            ModelState.Remove("TrangThai");

            if (ModelState.IsValid)
            {
                _context.SanPham_Them(sanpham);
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach();            // nap lai dropdown khi co loi, neu khong dropdown se trong
            return View(sanpham);
        }

        // GET: SanPhams/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanpham = _context.SanPham_CT(id.Value);
            if (sanpham == null) return NotFound();

            NapDanhSach();
            return View(sanpham);
        }

        // POST: SanPhams/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaSanPham,TenSanPham,MoTa,GiaNhapThamKhao,SoLuongTon,MucTonToiThieu,TrangThai,MaLoaiHang,MaThuongHieu,MaDonViTinh")] SanPham sanpham)
        {
            if (id != sanpham.MaSanPham) return NotFound();

            if (ModelState.IsValid)
            {
                _context.SanPham_Sua(sanpham);       // goi thu tuc, khong dung SaveChanges
                return RedirectToAction(nameof(Index));
            }
            NapDanhSach();
            return View(sanpham);
        }

        // GET: SanPhams/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var sanpham = _context.SanPham_CT(id.Value);
            if (sanpham == null) return NotFound();

            return View(sanpham);
        }

        // POST: SanPhams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _context.SanPham_Xoa(new SanPham { MaSanPham = id });
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                // Thu tuc bao loi khi san pham da co trong don mua
                TempData["Loi"] = ex.Message + " Hãy đổi trạng thái sang Ngừng kinh doanh thay vì xóa.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}