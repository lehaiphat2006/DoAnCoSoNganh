using Microsoft.EntityFrameworkCore;
using WebDoAn.Data;
using WebDoAn.Models;

namespace WebDoAn.Services
{
    //public class CongNoService
    //{
    //}
    // Tinh cong no = gia tri hang da nhan - tien da tra (tinh khi xem, khong luu)
    public static class CongNoService
    {
        // Chi tinh cho don da duyet tro len (khong tinh Nhap, Cho duyet, Da huy)
        private static readonly string[] TrangThaiTinh = { "Đã duyệt", "Đang nhận hàng", "Hoàn tất" };

        public static List<CongNoDon> TheoDon(AppDbContext ctx, int? maNhaCungCap = null, int? maDonMua = null)
        {
            var dons = ctx.DonMuas.AsNoTracking()
                .Where(d => TrangThaiTinh.Contains(d.TrangThai))
                .ToList();
            if (maNhaCungCap != null) dons = dons.Where(d => d.MaNhaCungCap == maNhaCungCap).ToList();
            if (maDonMua != null) dons = dons.Where(d => d.MaDonMua == maDonMua).ToList();

            var maDons = dons.Select(d => d.MaDonMua).ToHashSet();
            var nhanTheoDon = ctx.ChiTietDonMuas.AsNoTracking().ToList()
                .Where(c => maDons.Contains(c.MaDonMua))
                .GroupBy(c => c.MaDonMua)
                .ToDictionary(g => g.Key, g => g.Sum(c => c.SoLuongDaNhan * c.DonGia));
            var traTheoDon = ctx.ThanhToans.AsNoTracking().ToList()
                .Where(t => maDons.Contains(t.MaDonMua))
                .GroupBy(t => t.MaDonMua)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.SoTien));
            var tenNcc = ctx.NhaCungCaps.AsNoTracking().ToList()
                .ToDictionary(n => n.MaNhaCungCap, n => n.TenNhaCungCap);

            return dons.Select(d => new CongNoDon
            {
                MaDonMua = d.MaDonMua,
                MaNhaCungCap = d.MaNhaCungCap,
                TenNhaCungCap = tenNcc.TryGetValue(d.MaNhaCungCap, out var ten) ? ten : "",
                NgayLap = d.NgayLap,
                TrangThai = d.TrangThai,
                TongTien = d.TongTien,
                GiaTriDaNhan = nhanTheoDon.TryGetValue(d.MaDonMua, out var gt) ? gt : 0,
                DaTra = traTheoDon.TryGetValue(d.MaDonMua, out var tr) ? tr : 0
            }).OrderBy(x => x.MaDonMua).ToList();
        }

        public static List<CongNoNhaCungCap> TheoNhaCungCap(AppDbContext ctx)
        {
            var theoDon = TheoDon(ctx);
            var ds = theoDon.GroupBy(x => new { x.MaNhaCungCap, x.TenNhaCungCap })
                .Select(g => new CongNoNhaCungCap
                {
                    MaNhaCungCap = g.Key.MaNhaCungCap,
                    TenNhaCungCap = g.Key.TenNhaCungCap,
                    SoDon = g.Count(),
                    GiaTriDaNhan = g.Sum(x => x.GiaTriDaNhan),
                    DaTra = g.Sum(x => x.DaTra)
                }).ToList();

            // nha cung cap chua co don nao van hien (so 0) de du danh sach
            var co = ds.Select(x => x.MaNhaCungCap).ToHashSet();
            foreach (var n in ctx.NhaCungCaps.AsNoTracking().ToList().Where(n => !co.Contains(n.MaNhaCungCap)))
                ds.Add(new CongNoNhaCungCap { MaNhaCungCap = n.MaNhaCungCap, TenNhaCungCap = n.TenNhaCungCap });
            return ds.OrderByDescending(x => x.ConNo).ThenBy(x => x.TenNhaCungCap).ToList();
        }
    }
}
