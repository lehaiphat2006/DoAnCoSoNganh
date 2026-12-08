using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebDoAn.Data;
using Microsoft.EntityFrameworkCore;
namespace WebDoAn.Controllers
{
    //public class TonKhoController
    //{
    //}
    // Moi nguoi dung da dang nhap deu xem duoc (Nhan vien kho can xem ton kho).
    [Authorize]
    public class TonKhoController : Controller
    {
        private readonly AppDbContext _context;
        public TonKhoController(AppDbContext context) { _context = context; }

        // /TonKho?chiDuoiMuc=true de chi xem san pham duoi muc ton toi thieu
        public IActionResult Index(bool chiDuoiMuc = false)
        {
            var ds = _context.SanPhams.AsNoTracking().ToList()
                .Where(s => s.TrangThai == "Đang kinh doanh")
                .OrderBy(s => s.SoLuongTon - s.MucTonToiThieu).ThenBy(s => s.TenSanPham)
                .ToList();
            if (chiDuoiMuc) ds = ds.Where(s => s.SoLuongTon < s.MucTonToiThieu).ToList();
            ViewBag.ChiDuoiMuc = chiDuoiMuc;
            return View(ds);
        }
    }
}
