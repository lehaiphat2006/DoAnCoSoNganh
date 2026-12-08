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
    public class DonViTinhsController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;
        public DonViTinhsController(AppDbContext context) { _context = context; }

        // GET: DonViTinhs
        public IActionResult Index()
        {
            return View(_context.DonViTinh_DS());
        }

        // GET: DonViTinhs/Details/5
        public IActionResult Details(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.DonViTinh_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: DonViTinhs/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: DonViTinhs/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("TenDonViTinh")] DonViTinh item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.DonViTinh_Them(item);
                    TempData["ThanhCong"] = "Đã thêm đơn vị tính.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: DonViTinhs/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.DonViTinh_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: DonViTinhs/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte id, [Bind("MaDonViTinh,TenDonViTinh")] DonViTinh item)
        {
            if (id != item.MaDonViTinh) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.DonViTinh_Sua(item);
                    TempData["ThanhCong"] = "Đã cập nhật đơn vị tính.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: DonViTinhs/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.DonViTinh_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: DonViTinhs/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(byte id)
        {
            try
            {
                _context.DonViTinh_Xoa(new DonViTinh { MaDonViTinh = id });
                TempData["ThanhCong"] = "Đã xóa đơn vị tính.";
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
