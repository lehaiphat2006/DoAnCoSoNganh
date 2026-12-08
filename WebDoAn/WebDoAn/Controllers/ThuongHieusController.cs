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
    public class ThuongHieusController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;
        public ThuongHieusController(AppDbContext context) { _context = context; }

        // GET: ThuongHieus
        public IActionResult Index()
        {
            return View(_context.ThuongHieu_DS());
        }

        // GET: ThuongHieus/Details/5
        public IActionResult Details(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.ThuongHieu_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: ThuongHieus/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: ThuongHieus/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("TenThuongHieu")] ThuongHieu item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.ThuongHieu_Them(item);
                    TempData["ThanhCong"] = "Đã thêm thương hiệu.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: ThuongHieus/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.ThuongHieu_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: ThuongHieus/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte id, [Bind("MaThuongHieu,TenThuongHieu")] ThuongHieu item)
        {
            if (id != item.MaThuongHieu) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.ThuongHieu_Sua(item);
                    TempData["ThanhCong"] = "Đã cập nhật thương hiệu.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: ThuongHieus/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.ThuongHieu_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: ThuongHieus/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(byte id)
        {
            try
            {
                _context.ThuongHieu_Xoa(new ThuongHieu { MaThuongHieu = id });
                TempData["ThanhCong"] = "Đã xóa thương hiệu.";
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
