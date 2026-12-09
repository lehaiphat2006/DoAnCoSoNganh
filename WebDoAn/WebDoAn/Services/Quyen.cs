//namespace WebDoAn.Services
//{
//    public class Quyen
//    {
//    }
//}
using System.Security.Claims;

namespace WebDoAn.Services
{
    // MOT cho duy nhat quy dinh "vai tro nao thay chuc nang nao" tren giao dien (menu, nut, trang chu).
    // Muon doi quyen hien thi chi sua o day. Quyen THUC SU van do [Authorize(Roles=...)] o controller giu.
    public static class Quyen
    {
        private static bool La(ClaimsPrincipal u, params string[] vaiTro) => vaiTro.Any(u.IsInRole);

        // Loai hang, Don vi tinh, Thuong hieu
        public static bool XemDanhMuc(this ClaimsPrincipal u) => La(u, VaiTro.QuanTriVien, VaiTro.NhanVienMuaHang);
        // Nha cung cap, San pham
        public static bool XemNhaCungCapSanPham(this ClaimsPrincipal u) => La(u, VaiTro.QuanTriVien, VaiTro.NhanVienMuaHang, VaiTro.QuanLyCuaHang);
        // Them / sua / xoa danh muc, nha cung cap, san pham
        public static bool SuaDanhMuc(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang);

        public static bool XemDonMua(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.NhanVienKho, VaiTro.QuanLyCuaHang);
        public static bool XemPhieuNhap(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.NhanVienKho, VaiTro.QuanLyCuaHang);
        public static bool XemThanhToan(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.QuanLyCuaHang);
        public static bool XemCongNo(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.QuanLyCuaHang);
        public static bool XemLichSuMua(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.QuanLyCuaHang);
        public static bool XemBaoCao(this ClaimsPrincipal u) => La(u, VaiTro.QuanLyCuaHang);
        public static bool XemTonKho(this ClaimsPrincipal u) => La(u, VaiTro.NhanVienMuaHang, VaiTro.NhanVienKho, VaiTro.QuanLyCuaHang);
        public static bool QuanLyNguoiDung(this ClaimsPrincipal u) => La(u, VaiTro.QuanTriVien);
    }
}

