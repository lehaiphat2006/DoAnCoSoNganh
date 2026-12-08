using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebDoAn.Data;
using WebDoAn.Services;
using Microsoft.EntityFrameworkCore;
namespace WebDoAn.Controllers
{
    //public class CongNoController
    //{
    //}
    // Xem cong no: Quan ly cua hang + Nhan vien mua hang
    [Authorize(Roles = VaiTro.QuanLyCuaHang + "," + VaiTro.NhanVienMuaHang)]
    public class CongNoController : Controller
    {
        private readonly AppDbContext _context;
        public CongNoController(AppDbContext context) { _context = context; }

        // Cong no theo nha cung cap
        public IActionResult Index()
        {
            return View(CongNoService.TheoNhaCungCap(_context));
        }

        // Cong no tung don cua mot nha cung cap
        public IActionResult ChiTiet(int? id)
        {
            if (id == null) return NotFound();
            var ncc = _context.NhaCungCap_CT(id.Value);
            if (ncc == null) return NotFound();
            ViewBag.NhaCungCap = ncc;
            return View(CongNoService.TheoDon(_context, maNhaCungCap: id.Value));
        }
    }
}
