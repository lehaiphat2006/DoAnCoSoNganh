//namespace WebDoAn.Services
//{
//    public class TaiKhoanService
//    {
//    }
//}
using WebDoAn.Data;
using WebDoAn.Models;

namespace WebDoAn.Services
{
    // Tra cuu / kiem tra trung tai khoan (dung procedure NguoiDung_DS co san, loc trong bo nho
    // vi bang NguoiDung rat nho).
    public static class TaiKhoanService
    {
        public static string ChuanHoaEmail(string? email) => (email ?? "").Trim().ToLowerInvariant();

        // Dang nhap bang ten dang nhap HOAC email. Ten dang nhap khong the chua '@' nen khong nham lan.
        public static NguoiDung? TimTheoDinhDanh(AppDbContext ctx, string? nhap)
        {
            nhap = (nhap ?? "").Trim();
            if (nhap.Length == 0) return null;
            if (nhap.Contains('@'))
            {
                var email = ChuanHoaEmail(nhap);
                return ctx.NguoiDung_DS().FirstOrDefault(n => ChuanHoaEmail(n.Email) == email);
            }
            return ctx.NguoiDung_TheoTen(nhap);
        }

        public static NguoiDung? TimTheoSoDienThoai(AppDbContext ctx, string? sdt)
        {
            sdt = (sdt ?? "").Trim();
            if (sdt.Length == 0) return null;
            return ctx.NguoiDung_DS().FirstOrDefault(n => (n.SoDienThoai ?? "").Trim() == sdt);
        }

        // boQuaMa: khi sua tai khoan thi bo qua chinh no
        public static bool EmailDaCo(AppDbContext ctx, string? email, byte? boQuaMa = null)
        {
            var e = ChuanHoaEmail(email);
            if (e.Length == 0) return false;
            return ctx.NguoiDung_DS().Any(n => n.MaNguoiDung != boQuaMa && ChuanHoaEmail(n.Email) == e);
        }

        public static bool SoDienThoaiDaCo(AppDbContext ctx, string? sdt, byte? boQuaMa = null)
        {
            var s = (sdt ?? "").Trim();
            if (s.Length == 0) return false;
            return ctx.NguoiDung_DS().Any(n => n.MaNguoiDung != boQuaMa && (n.SoDienThoai ?? "").Trim() == s);
        }
    }
}
