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
    public class LoaiHangsController : Controller
    {
        //private const string QuyenSua = VaiTro.QuanTriVien + "," + VaiTro.NhanVienMuaHang;
        private const string QuyenSua = VaiTro.NhanVienMuaHang;

        private readonly AppDbContext _context;
        public LoaiHangsController(AppDbContext context) { _context = context; }

        // GET: LoaiHangs
        public IActionResult Index()
        {
            return View(_context.LoaiHang_DS());
        }

        // GET: LoaiHangs/Details/5
        public IActionResult Details(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.LoaiHang_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: LoaiHangs/Create
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: LoaiHangs/Create
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Create([Bind("TenLoaiHang")] LoaiHang item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.LoaiHang_Them(item);
                    TempData["ThanhCong"] = "Đã thêm loại hàng.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: LoaiHangs/Edit/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.LoaiHang_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: LoaiHangs/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult Edit(byte id, [Bind("MaLoaiHang,TenLoaiHang")] LoaiHang item)
        {
            if (id != item.MaLoaiHang) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.LoaiHang_Sua(item);
                    TempData["ThanhCong"] = "Đã cập nhật loại hàng.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Microsoft.Data.SqlClient.SqlException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(item);
        }

        // GET: LoaiHangs/Delete/5
        [Authorize(Roles = QuyenSua)]
        public IActionResult Delete(byte? id)
        {
            if (id == null) return NotFound();
            var item = _context.LoaiHang_CT(id.Value);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: LoaiHangs/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        [Authorize(Roles = QuyenSua)]
        public IActionResult DeleteConfirmed(byte id)
        {
            try
            {
                _context.LoaiHang_Xoa(new LoaiHang { MaLoaiHang = id });
                TempData["ThanhCong"] = "Đã xóa loại hàng.";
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
