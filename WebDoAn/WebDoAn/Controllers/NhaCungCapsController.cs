using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;

namespace WebDoAn.Controllers
{
    // Moi tai khoan da dang nhap duoc XEM; them/sua/xoa: Quan tri vien + Nhan vien mua hang
    [Authorize]
    public class NhaCungCapsController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;
        public NhaCungCapsController(AppDbContext context) { _context = context; }

        // GET: NhaCungCaps
        public IActionResult Index()
        {
            return View(_context.NhaCungCap_DS());
        }

        // GET: NhaCungCaps/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var item = _context.NhaCungCap_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: NhaCungCaps/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            return View(new NhaCungCap { TrangThai = "Đang hợp tác" });
        }

        // POST: NhaCungCaps/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("TenNhaCungCap,DiaChi,SoDienThoai,Email,NguoiLienHe,MaSoThue,DieuKhoanThanhToan,TrangThai")] NhaCungCap item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.NhaCungCap_Them(item);
                    TempData["ThanhCong"] = "Đã thêm nhà cung cấp.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: NhaCungCaps/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var item = _context.NhaCungCap_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: NhaCungCaps/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(int id, [Bind("MaNhaCungCap,TenNhaCungCap,DiaChi,SoDienThoai,Email,NguoiLienHe,MaSoThue,DieuKhoanThanhToan,TrangThai")] NhaCungCap item)
        {
            if (id != item.MaNhaCungCap) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.NhaCungCap_Sua(item);
                    TempData["ThanhCong"] = "Đã cập nhật nhà cung cấp.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: NhaCungCaps/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var item = _context.NhaCungCap_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: NhaCungCaps/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _context.NhaCungCap_Xoa(new NhaCungCap { MaNhaCungCap = id });
                TempData["ThanhCong"] = "Đã xóa nhà cung cấp.";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                // procedure bao loi tieng Viet neu du lieu dang duoc su dung
                TempData["Loi"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
