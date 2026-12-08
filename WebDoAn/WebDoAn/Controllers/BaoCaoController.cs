
//public class BaoCaoController
//{
//}
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Rendering;
    
using WebDoAn.Data;
using WebDoAn.Models;
using WebDoAn.Services;
namespace WebDoAn.Controllers
    {
        [Authorize(Roles = VaiTro.QuanLyCuaHang + "," + VaiTro.NhanVienMuaHang)]
        public class BaoCaoController : Controller
        {
            private readonly AppDbContext _context;
            public BaoCaoController(AppDbContext context) { _context = context; }

            // ===== Thong ke mua hang (chi Quan ly cua hang) =====
            [Authorize(Roles = VaiTro.QuanLyCuaHang)]
            public IActionResult Index(int? nam, string? sapXep)
            {
                int namXem = nam ?? DateTime.Today.Year;
                var dons = _context.DonMuas.AsNoTracking().ToList();
                var tenNcc = _context.NhaCungCaps.AsNoTracking().ToList().ToDictionary(n => n.MaNhaCungCap, n => n.TenNhaCungCap);
                var dongDon = _context.ChiTietDonMuas.AsNoTracking().ToList();
                var dongDonTheoMa = dongDon.ToDictionary(c => c.MaChiTietDonMua);
                var phieuXacNhan = _context.PhieuNhaps.AsNoTracking().ToList()
                    .Where(p => p.TrangThai == "Đã xác nhận" && p.NgayNhan.Year == namXem).ToList();
                var maPhieu = phieuXacNhan.ToDictionary(p => p.MaPhieuNhap);
                var dongNhap = _context.ChiTietPhieuNhaps.AsNoTracking().ToList()
                    .Where(c => maPhieu.ContainsKey(c.MaPhieuNhap) && dongDonTheoMa.ContainsKey(c.MaChiTietDonMua))
                    .Select(c => new
                    {
                        Thang = maPhieu[c.MaPhieuNhap].NgayNhan.Month,
                        MaSanPham = dongDonTheoMa[c.MaChiTietDonMua].MaSanPham,
                        c.SoLuongNhan,
                        GiaTri = c.SoLuongNhan * dongDonTheoMa[c.MaChiTietDonMua].DonGia
                    }).ToList();

                var vm = new BaoCaoViewModel { Nam = namXem, SapXep = sapXep == "giatri" ? "giatri" : "soluong" };
                vm.CacNam = dons.Select(d => d.NgayLap.Year).Append(DateTime.Today.Year).Distinct().OrderByDescending(x => x).ToList();

                // Theo thang: so don moi (khong tinh Nhap, Da huy) va gia tri hang da nhan
                for (int m = 1; m <= 12; m++)
                {
                    vm.Thangs.Add(new BaoCaoThang
                    {
                        Thang = m,
                        SoDonMoi = dons.Count(d => d.NgayLap.Year == namXem && d.NgayLap.Month == m
                                                   && d.TrangThai != "Nháp" && d.TrangThai != "Đã hủy"),
                        GiaTriNhan = dongNhap.Where(x => x.Thang == m).Sum(x => x.GiaTri)
                    });
                }

                // Theo nam (moi nam co du lieu): so don moi va gia tri hang da nhan
                var phieuTatCa = _context.PhieuNhaps.AsNoTracking().ToList()
                    .Where(p => p.TrangThai == "Đã xác nhận").ToDictionary(p => p.MaPhieuNhap);
                var giaTriTheoNam = _context.ChiTietPhieuNhaps.AsNoTracking().ToList()
                    .Where(c => phieuTatCa.ContainsKey(c.MaPhieuNhap) && dongDonTheoMa.ContainsKey(c.MaChiTietDonMua))
                    .GroupBy(c => phieuTatCa[c.MaPhieuNhap].NgayNhan.Year)
                    .ToDictionary(g => g.Key, g => g.Sum(c => c.SoLuongNhan * dongDonTheoMa[c.MaChiTietDonMua].DonGia));
                var cacNamCoDuLieu = dons.Select(d => d.NgayLap.Year).Concat(giaTriTheoNam.Keys).Distinct().OrderByDescending(x => x);
                foreach (var y in cacNamCoDuLieu)
                {
                    vm.TheoNam.Add(new BaoCaoNam
                    {
                        Nam = y,
                        SoDonMoi = dons.Count(d => d.NgayLap.Year == y && d.TrangThai != "Nháp" && d.TrangThai != "Đã hủy"),
                        GiaTriNhan = giaTriTheoNam.TryGetValue(y, out var gt) ? gt : 0
                    });
                }

                // Theo nha cung cap (toan bo thoi gian): so don, gia tri hang nhan, da tra, con no
                vm.TheoNhaCungCap = CongNoService.TheoNhaCungCap(_context);

                // San pham nhap nhieu trong nam (top 10 theo so luong)
                var sanPhams = _context.SanPhams.AsNoTracking().ToList().ToDictionary(s => s.MaSanPham);
                vm.NhapNhieu = dongNhap.GroupBy(x => x.MaSanPham)
                    .Select(g => new BaoCaoSanPham
                    {
                        MaSanPham = g.Key,
                        TenSanPham = sanPhams.TryGetValue(g.Key, out var sp) ? sp.TenSanPham : "",
                        SoLuong = g.Sum(x => x.SoLuongNhan),
                        GiaTri = g.Sum(x => x.GiaTri)
                    }).ToList();
                vm.NhapNhieu = (vm.SapXep == "giatri" ? vm.NhapNhieu.OrderByDescending(x => x.GiaTri) : vm.NhapNhieu.OrderByDescending(x => x.SoLuong)).Take(10).ToList();

                // San pham duoi muc ton toi thieu (dang kinh doanh)
                vm.DuoiTonToiThieu = sanPhams.Values
                    .Where(s => s.TrangThai == "Đang kinh doanh" && s.SoLuongTon < s.MucTonToiThieu)
                    .Select(s => new BaoCaoSanPham
                    {
                        MaSanPham = s.MaSanPham,
                        TenSanPham = s.TenSanPham,
                        SoLuongTon = s.SoLuongTon,
                        MucTonToiThieu = s.MucTonToiThieu
                    }).OrderBy(x => x.SoLuongTon - x.MucTonToiThieu).ToList();

                // Don qua han giao ma chua nhan du
                var homNay = DateTime.Today;
                var conThieuTheoDon = dongDon.GroupBy(c => c.MaDonMua)
                    .ToDictionary(g => g.Key, g => g.Sum(c => c.SoLuongDat - c.SoLuongDaNhan));
                vm.QuaHan = dons
                    .Where(d => (d.TrangThai == "Đã duyệt" || d.TrangThai == "Đang nhận hàng")
                                && d.NgayDuKienGiao != null && d.NgayDuKienGiao.Value.Date < homNay
                                && conThieuTheoDon.TryGetValue(d.MaDonMua, out var thieu) && thieu > 0)
                    .Select(d => new DonQuaHan
                    {
                        MaDonMua = d.MaDonMua,
                        TenNhaCungCap = tenNcc.TryGetValue(d.MaNhaCungCap, out var t) ? t : "",
                        NgayDuKienGiao = d.NgayDuKienGiao!.Value,
                        SoNgayTre = (homNay - d.NgayDuKienGiao.Value.Date).Days,
                        SoLuongConThieu = conThieuTheoDon[d.MaDonMua]
                    }).OrderByDescending(x => x.SoNgayTre).ToList();

                return View(vm);
            }

            // ===== Lich su mua cua mot san pham (Nhan vien mua hang + Quan ly) =====
            public IActionResult LichSuMua(int? maSanPham)
            {
                ViewBag.SanPhams = new SelectList(_context.SanPhams.AsNoTracking().OrderBy(s => s.TenSanPham).ToList(),
                                                  "MaSanPham", "TenSanPham", maSanPham);
                var vm = new LichSuMuaViewModel();
                if (maSanPham == null) return View(vm);

                vm.SanPham = _context.SanPhams.AsNoTracking().FirstOrDefault(s => s.MaSanPham == maSanPham.Value);
                if (vm.SanPham == null) return NotFound();

                var dons = _context.DonMuas.AsNoTracking().ToList()
                    .Where(d => d.TrangThai != "Nháp" && d.TrangThai != "Chờ duyệt" && d.TrangThai != "Đã hủy")
                    .ToDictionary(d => d.MaDonMua);
                var tenNcc = _context.NhaCungCaps.AsNoTracking().ToList().ToDictionary(n => n.MaNhaCungCap, n => n.TenNhaCungCap);

                vm.Dong = _context.ChiTietDonMuas.AsNoTracking().ToList()
                    .Where(c => c.MaSanPham == maSanPham.Value && dons.ContainsKey(c.MaDonMua))
                    .Select(c => new LichSuMuaDong
                    {
                        Ngay = dons[c.MaDonMua].NgayLap,
                        MaDonMua = c.MaDonMua,
                        TenNhaCungCap = tenNcc.TryGetValue(dons[c.MaDonMua].MaNhaCungCap, out var t) ? t : "",
                        TrangThai = dons[c.MaDonMua].TrangThai,
                        SoLuong = c.SoLuongDat,
                        DonGia = c.DonGia
                    }).OrderByDescending(x => x.Ngay).ThenByDescending(x => x.MaDonMua).ToList();

                vm.SoSanh = vm.Dong.GroupBy(x => x.TenNhaCungCap)
                    .Select(g => new SoSanhGia
                    {
                        TenNhaCungCap = g.Key,
                        SoLanMua = g.Count(),
                        GiaThapNhat = g.Min(x => x.DonGia),
                        GiaCaoNhat = g.Max(x => x.DonGia),
                        GiaGanNhat = g.OrderByDescending(x => x.Ngay).ThenByDescending(x => x.MaDonMua).First().DonGia
                    }).OrderBy(x => x.GiaGanNhat).ToList();
                return View(vm);
            }
        }
    }


