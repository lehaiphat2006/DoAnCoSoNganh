using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebDoAn.Models;

namespace WebDoAn.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        // Bang NhaCungCap -------------------------------------------------------------------
        public DbSet<NhaCungCap> NhaCungCaps { get; set; }

        // 1. Danh sach
        public List<NhaCungCap> NhaCungCap_DS()
        {
            return NhaCungCaps.FromSqlRaw("EXEC NhaCungCap_DS").ToList();
        }

        // 2. Chi tiet
        //public int NhaCungCap_CT(NhaCungCap n)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "NhaCungCap_CT";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaNhaCungCap", n.MaNhaCungCap));
        //    cmd.Parameters.Add(new SqlParameter("@TenNhaCungCap", n.TenNhaCungCap));
        //    cmd.Parameters.Add(new SqlParameter("@DiaChi", (object)n.DiaChi ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)n.SoDienThoai ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@Email", (object)n.Email ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@NguoiLienHe", (object)n.NguoiLienHe ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@MaSoThue", (object)n.MaSoThue ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@DieuKhoanThanhToan", (object)n.DieuKhoanThanhToan ?? DBNull.Value));
        //    Database.OpenConnection();
        //    var kq = cmd.ExecuteNonQuery();
        //    Database.CloseConnection();
        //    return kq;
        //}
        public NhaCungCap? NhaCungCap_CT(int ma)
        {
            return NhaCungCaps.FromSqlRaw("EXEC NhaCungCap_CT @MaNhaCungCap", new SqlParameter("@MaNhaCungCap", ma))
                .AsEnumerable().FirstOrDefault();
        }
        // 3. Them
        public int NhaCungCap_Them(NhaCungCap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCungCap_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenNhaCungCap", n.TenNhaCungCap));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", (object)n.DiaChi ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)n.SoDienThoai ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", (object)n.Email ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@NguoiLienHe", (object)n.NguoiLienHe ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaSoThue", (object)n.MaSoThue ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DieuKhoanThanhToan", (object)n.DieuKhoanThanhToan ?? DBNull.Value));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int NhaCungCap_Sua(NhaCungCap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCungCap_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNhaCungCap", n.MaNhaCungCap));
            cmd.Parameters.Add(new SqlParameter("@TenNhaCungCap", n.TenNhaCungCap));
            cmd.Parameters.Add(new SqlParameter("@DiaChi", (object)n.DiaChi ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)n.SoDienThoai ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", (object)n.Email ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@NguoiLienHe", (object)n.NguoiLienHe ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaSoThue", (object)n.MaSoThue ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@DieuKhoanThanhToan", (object)n.DieuKhoanThanhToan ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int NhaCungCap_Xoa(NhaCungCap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NhaCungCap_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNhaCungCap", n.MaNhaCungCap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // Bang LoaiHang -------------------------------------------------------------------
        public DbSet<LoaiHang> LoaiHangs { get; set; }

        // 1. Danh sach
        public List<LoaiHang> LoaiHang_DS()
        {
            return LoaiHangs.FromSqlRaw("EXEC LoaiHang_DS").ToList();
        }

        // 2. Chi tiet
        //public int LoaiHang_CT(LoaiHang l)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "LoaiHang_CT";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", l.MaLoaiHang));
        //    cmd.Parameters.Add(new SqlParameter("@TenLoaiHang", l.TenLoaiHang));
        //    Database.OpenConnection();
        //    var kq = cmd.ExecuteNonQuery();
        //    Database.CloseConnection();
        //    return kq;
        //}
        public LoaiHang? LoaiHang_CT(byte ma)
        {
            return LoaiHangs.FromSqlRaw("EXEC LoaiHang_CT @MaLoaiHang",
                    new SqlParameter("@MaLoaiHang", ma))
                .AsEnumerable().FirstOrDefault();
        }

        // 3. Them
        public int LoaiHang_Them(LoaiHang l)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiHang_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", l.MaLoaiHang));
            cmd.Parameters.Add(new SqlParameter("@TenLoaiHang", l.TenLoaiHang));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int LoaiHang_Sua(LoaiHang l)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiHang_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", l.MaLoaiHang));
            cmd.Parameters.Add(new SqlParameter("@TenLoaiHang", l.TenLoaiHang));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int LoaiHang_Xoa(LoaiHang l)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "LoaiHang_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", l.MaLoaiHang));
            
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }


        // Bang ThuongHieu -------------------------------------------------------------------
        public DbSet<ThuongHieu> ThuongHieus { get; set; }

        // 1. Danh sach
        public List<ThuongHieu> ThuongHieu_DS()
        {
            return ThuongHieus.FromSqlRaw("EXEC ThuongHieu_DS").ToList();
        }

        // 2. Chi tiet
        //public int ThuongHieu_CT(ThuongHieu th)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "ThuongHieu_CT";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaThuongHieu", th.MaThuongHieu));
        //    cmd.Parameters.Add(new SqlParameter("@TenThuongHieu", th.TenThuongHieu));
        //    Database.OpenConnection();
        //    var kq = cmd.ExecuteNonQuery();
        //    Database.CloseConnection();
        //    return kq;
        //}
        public ThuongHieu? ThuongHieu_CT(byte ma)
        {
            return ThuongHieus.FromSqlRaw("EXEC ThuongHieu_CT @MaThuongHieu",
                    new SqlParameter("@MaThuongHieu", ma))
                .AsEnumerable().FirstOrDefault();
        }

        // 3. Them
        public int ThuongHieu_Them(ThuongHieu th)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThuongHieu_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", l.MaLoaiHang));
            cmd.Parameters.Add(new SqlParameter("@TenThuongHieu", th.TenThuongHieu));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int ThuongHieu_Sua(ThuongHieu th)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThuongHieu_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaThuongHieu", th.MaThuongHieu));
            cmd.Parameters.Add(new SqlParameter("@TenThuongHieu", th.TenThuongHieu));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int ThuongHieu_Xoa(ThuongHieu th)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThuongHieu_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaThuongHieu", th.MaThuongHieu));

            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }


        // Bang DonViTinh -------------------------------------------------------------------
        public DbSet<DonViTinh> DonViTinhs { get; set; }

        // 1. Danh sach
        public List<DonViTinh> DonViTinh_DS()
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_DS").ToList();
        }

        // 2. Chi tiet
        //public int DonViTinh_CT(DonViTinh dvt)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "DonViTinh_CT";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaDonViTinh", dvt.MaDonViTinh));
        //    cmd.Parameters.Add(new SqlParameter("@TenDonViTinh", dvt.TenDonViTinh));
        //    Database.OpenConnection();
        //    var kq = cmd.ExecuteNonQuery();
        //    Database.CloseConnection();
        //    return kq;
        //}
        public DonViTinh? DonViTinh_CT(byte ma)
        {
            return DonViTinhs.FromSqlRaw("EXEC DonViTinh_CT @MaDonViTinh",
                    new SqlParameter("@MaDonViTinh", ma))
                .AsEnumerable().FirstOrDefault();
        }
        // 3. Them
        public int DonViTinh_Them(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add(new SqlParameter("@TenDonViTinh", dvt.TenDonViTinh));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int DonViTinh_Sua(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDonViTinh", dvt.MaDonViTinh));
            cmd.Parameters.Add(new SqlParameter("@TenDonViTinh", dvt.TenDonViTinh));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int DonViTinh_Xoa(DonViTinh dvt)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonViTinh_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDonViTinh", dvt.MaDonViTinh));

            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== NguoiDung ===================
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        // 1. Danh sach
        public List<NguoiDung> NguoiDung_DS()
        {
            return NguoiDungs.FromSqlRaw("EXEC NguoiDung_DS").ToList();
        }

        // 2. Chi tiet (nhan ma, tra ve 1 dong; null neu khong co)
        //public NguoiDung? NguoiDung_CT(byte ma)
        //{
        //    return NguoiDungs.FromSqlRaw("EXEC NguoiDung_CT @MaNguoiDung", new SqlParameter("@MaNguoiDung", ma))
        //        .AsEnumerable().FirstOrDefault();
        //}
        //public int NguoiDung_CT(NguoiDung nd)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "NguoiDung_CT";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaNguoiDung", nd.MaNguoiDung));
        //    cmd.Parameters.Add(new SqlParameter("@TenDangNhap", nd.TenDangNhap));
        //    cmd.Parameters.Add(new SqlParameter("@MatKhauMaHoa", nd.MatKhauMaHoa));
        //    cmd.Parameters.Add(new SqlParameter("@HoTen", nd.HoTen));
        //    cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)nd.SoDienThoai ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@Email", (object)nd.Email ?? DBNull.Value));
        //    cmd.Parameters.Add(new SqlParameter("@VaiTro", nd.VaiTro));
        //    cmd.Parameters.Add(new SqlParameter("@KichHoat", nd.KichHoat));
        //    Database.OpenConnection();
        //    var kq = cmd.ExecuteNonQuery();
        //    Database.CloseConnection();
        //    return kq;
        //}
        // 2. Chi tiet (nhan ma, tra ve 1 dong; null neu khong co)
        public NguoiDung? NguoiDung_CT(byte ma)
        {
            return NguoiDungs.FromSqlRaw("EXEC NguoiDung_CT @MaNguoiDung",
                    new SqlParameter("@MaNguoiDung", ma))
                .AsEnumerable().FirstOrDefault();
        }
        // 3. Them
        public int NguoiDung_Them(NguoiDung nd)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NguoiDung_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenDangNhap", nd.TenDangNhap));
            cmd.Parameters.Add(new SqlParameter("@MatKhauMaHoa", nd.MatKhauMaHoa));
            cmd.Parameters.Add(new SqlParameter("@HoTen", nd.HoTen));
            cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)nd.SoDienThoai ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", (object)nd.Email ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@VaiTro", nd.VaiTro));
            cmd.Parameters.Add(new SqlParameter("@KichHoat", nd.KichHoat));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int NguoiDung_Sua(NguoiDung nd)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NguoiDung_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNguoiDung", nd.MaNguoiDung));
            cmd.Parameters.Add(new SqlParameter("@TenDangNhap", nd.TenDangNhap));
            cmd.Parameters.Add(new SqlParameter("@HoTen", nd.HoTen));
            cmd.Parameters.Add(new SqlParameter("@SoDienThoai", (object)nd.SoDienThoai ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@Email", (object)nd.Email ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@VaiTro", nd.VaiTro));
            cmd.Parameters.Add(new SqlParameter("@KichHoat", nd.KichHoat));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int NguoiDung_Xoa(NguoiDung nd)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NguoiDung_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNguoiDung", nd.MaNguoiDung));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== Dang nhap ===================
        public NguoiDung? NguoiDung_TheoTen(string tenDangNhap)
        {
            return NguoiDungs.FromSqlRaw("EXEC NguoiDung_TheoTen @TenDangNhap",
                    new SqlParameter("@TenDangNhap", tenDangNhap))
                .AsEnumerable().FirstOrDefault();
        }

        public int NguoiDung_DoiMatKhau(byte ma, string matKhauMaHoa)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "NguoiDung_DoiMatKhau";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaNguoiDung", ma));
            cmd.Parameters.Add(new SqlParameter("@MatKhauMaHoa", matKhauMaHoa));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== SanPham ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
        public DbSet<SanPham> SanPhams { get; set; }
        public List<SanPham> SanPham_DS()
        {
            var ds = SanPhams.FromSqlRaw("EXEC SanPham_DS").ToList();
            foreach (var item in ds)
            {
                item.LoaiHang = LoaiHang_CT(item.MaLoaiHang);
                item.ThuongHieu = ThuongHieu_CT(item.MaThuongHieu);
                item.DonViTinh = DonViTinh_CT(item.MaDonViTinh);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public SanPham? SanPham_CT(int ma)
        {
            var kq = SanPhams.FromSqlRaw("EXEC SanPham_CT @MaSanPham", new SqlParameter("@MaSanPham", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.LoaiHang = LoaiHang_CT(kq.MaLoaiHang);
                kq.ThuongHieu = ThuongHieu_CT(kq.MaThuongHieu);
                kq.DonViTinh = DonViTinh_CT(kq.MaDonViTinh);
            }
            return kq;
        }

        // 3. Them
        public int SanPham_Them(SanPham n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@TenSanPham", n.TenSanPham));
            cmd.Parameters.Add(new SqlParameter("@MoTa", (object?)n.MoTa ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@GiaNhapThamKhao", n.GiaNhapThamKhao));
            cmd.Parameters.Add(new SqlParameter("@SoLuongTon", n.SoLuongTon));
            cmd.Parameters.Add(new SqlParameter("@MucTonToiThieu", n.MucTonToiThieu));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", n.MaLoaiHang));
            cmd.Parameters.Add(new SqlParameter("@MaThuongHieu", n.MaThuongHieu));
            cmd.Parameters.Add(new SqlParameter("@MaDonViTinh", n.MaDonViTinh));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int SanPham_Sua(SanPham n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSanPham", n.MaSanPham));
            cmd.Parameters.Add(new SqlParameter("@TenSanPham", n.TenSanPham));
            cmd.Parameters.Add(new SqlParameter("@MoTa", (object?)n.MoTa ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@GiaNhapThamKhao", n.GiaNhapThamKhao));
            cmd.Parameters.Add(new SqlParameter("@SoLuongTon", n.SoLuongTon));
            cmd.Parameters.Add(new SqlParameter("@MucTonToiThieu", n.MucTonToiThieu));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@MaLoaiHang", n.MaLoaiHang));
            cmd.Parameters.Add(new SqlParameter("@MaThuongHieu", n.MaThuongHieu));
            cmd.Parameters.Add(new SqlParameter("@MaDonViTinh", n.MaDonViTinh));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int SanPham_Xoa(SanPham n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SanPham_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaSanPham", n.MaSanPham));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }
        // =================== DonMua ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
        public DbSet<DonMua> DonMuas { get; set; }
        public List<DonMua> DonMua_DS()
        {
            var ds = DonMuas.FromSqlRaw("EXEC DonMua_DS").ToList();
            foreach (var item in ds)
            {
                item.NhaCungCap = NhaCungCap_CT(item.MaNhaCungCap);
                item.NguoiLap = NguoiDung_CT(item.MaNguoiLap);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public DonMua? DonMua_CT(int ma)
        {
            var kq = DonMuas.FromSqlRaw("EXEC DonMua_CT @MaDonMua", new SqlParameter("@MaDonMua", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.NhaCungCap = NhaCungCap_CT(kq.MaNhaCungCap);
                kq.NguoiLap = NguoiDung_CT(kq.MaNguoiLap);
            }
            return kq;
        }

        // 3. Them
        public int DonMua_Them(DonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMua_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NgayLap", n.NgayLap));
            cmd.Parameters.Add(new SqlParameter("@NgayDuKienGiao", (object?)n.NgayDuKienGiao ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@TongTien", n.TongTien));
            cmd.Parameters.Add(new SqlParameter("@MaNhaCungCap", n.MaNhaCungCap));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiLap", n.MaNguoiLap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int DonMua_Sua(DonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMua_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@NgayLap", n.NgayLap));
            cmd.Parameters.Add(new SqlParameter("@NgayDuKienGiao", (object?)n.NgayDuKienGiao ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@TongTien", n.TongTien));
            cmd.Parameters.Add(new SqlParameter("@MaNhaCungCap", n.MaNhaCungCap));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiLap", n.MaNguoiLap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int DonMua_Xoa(DonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "DonMua_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== ChiTietDonMua ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
        public DbSet<ChiTietDonMua> ChiTietDonMuas { get; set; }
        public List<ChiTietDonMua> ChiTietDonMua_DS()
        {
            var ds = ChiTietDonMuas.FromSqlRaw("EXEC ChiTietDonMua_DS").ToList();
            foreach (var item in ds)
            {
                item.DonMua = DonMua_CT(item.MaDonMua);
                item.SanPham = SanPham_CT(item.MaSanPham);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public ChiTietDonMua? ChiTietDonMua_CT(int ma)
        {
            var kq = ChiTietDonMuas.FromSqlRaw("EXEC ChiTietDonMua_CT @MaChiTietDonMua", new SqlParameter("@MaChiTietDonMua", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.DonMua = DonMua_CT(kq.MaDonMua);
                kq.SanPham = SanPham_CT(kq.MaSanPham);
            }
            return kq;
        }

        // 3. Them
        public int ChiTietDonMua_Them(ChiTietDonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietDonMua_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SoLuongDat", n.SoLuongDat));
            cmd.Parameters.Add(new SqlParameter("@DonGia", n.DonGia));
            cmd.Parameters.Add(new SqlParameter("@SoLuongDaNhan", n.SoLuongDaNhan));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaSanPham", n.MaSanPham));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int ChiTietDonMua_Sua(ChiTietDonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietDonMua_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaChiTietDonMua", n.MaChiTietDonMua));
            cmd.Parameters.Add(new SqlParameter("@SoLuongDat", n.SoLuongDat));
            cmd.Parameters.Add(new SqlParameter("@DonGia", n.DonGia));
            cmd.Parameters.Add(new SqlParameter("@SoLuongDaNhan", n.SoLuongDaNhan));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaSanPham", n.MaSanPham));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int ChiTietDonMua_Xoa(ChiTietDonMua n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietDonMua_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaChiTietDonMua", n.MaChiTietDonMua));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== PhieuNhap ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
        public DbSet<PhieuNhap> PhieuNhaps { get; set; }
        public List<PhieuNhap> PhieuNhap_DS()
        {
            var ds = PhieuNhaps.FromSqlRaw("EXEC PhieuNhap_DS").ToList();
            foreach (var item in ds)
            {
                item.DonMua = DonMua_CT(item.MaDonMua);
                item.NguoiNhan = NguoiDung_CT(item.MaNguoiNhan);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public PhieuNhap? PhieuNhap_CT(int ma)
        {
            var kq = PhieuNhaps.FromSqlRaw("EXEC PhieuNhap_CT @MaPhieuNhap", new SqlParameter("@MaPhieuNhap", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.DonMua = DonMua_CT(kq.MaDonMua);
                kq.NguoiNhan = NguoiDung_CT(kq.MaNguoiNhan);
            }
            return kq;
        }

        // 3. Them
        public int PhieuNhap_Them(PhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhieuNhap_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NgayNhan", n.NgayNhan));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiNhan", n.MaNguoiNhan));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int PhieuNhap_Sua(PhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhieuNhap_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaPhieuNhap", n.MaPhieuNhap));
            cmd.Parameters.Add(new SqlParameter("@NgayNhan", n.NgayNhan));
            cmd.Parameters.Add(new SqlParameter("@TrangThai", n.TrangThai));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiNhan", n.MaNguoiNhan));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int PhieuNhap_Xoa(PhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhieuNhap_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaPhieuNhap", n.MaPhieuNhap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }
        // Xac nhan phieu nhap (thu tuc PhieuNhap_XacNhan chay trong 1 giao dich)
        public int PhieuNhap_XacNhan(int maPhieuNhap)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "PhieuNhap_XacNhan";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaPhieuNhap", maPhieuNhap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }


        // =================== ChiTietPhieuNhap ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
        public DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public List<ChiTietPhieuNhap> ChiTietPhieuNhap_DS()
        {
            var ds = ChiTietPhieuNhaps.FromSqlRaw("EXEC ChiTietPhieuNhap_DS").ToList();
            foreach (var item in ds)
            {
                item.PhieuNhap = PhieuNhap_CT(item.MaPhieuNhap);
                item.ChiTietDonMua = ChiTietDonMua_CT(item.MaChiTietDonMua);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public ChiTietPhieuNhap? ChiTietPhieuNhap_CT(int ma)
        {
            var kq = ChiTietPhieuNhaps.FromSqlRaw("EXEC ChiTietPhieuNhap_CT @MaChiTietPhieuNhap", new SqlParameter("@MaChiTietPhieuNhap", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.PhieuNhap = PhieuNhap_CT(kq.MaPhieuNhap);
                kq.ChiTietDonMua = ChiTietDonMua_CT(kq.MaChiTietDonMua);
            }
            return kq;
        }

        // 3. Them
        public int ChiTietPhieuNhap_Them(ChiTietPhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietPhieuNhap_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SoLuongNhan", n.SoLuongNhan));
            cmd.Parameters.Add(new SqlParameter("@MaPhieuNhap", n.MaPhieuNhap));
            cmd.Parameters.Add(new SqlParameter("@MaChiTietDonMua", n.MaChiTietDonMua));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int ChiTietPhieuNhap_Sua(ChiTietPhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietPhieuNhap_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaChiTietPhieuNhap", n.MaChiTietPhieuNhap));
            cmd.Parameters.Add(new SqlParameter("@SoLuongNhan", n.SoLuongNhan));
            cmd.Parameters.Add(new SqlParameter("@MaPhieuNhap", n.MaPhieuNhap));
            cmd.Parameters.Add(new SqlParameter("@MaChiTietDonMua", n.MaChiTietDonMua));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int ChiTietPhieuNhap_Xoa(ChiTietPhieuNhap n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ChiTietPhieuNhap_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaChiTietPhieuNhap", n.MaChiTietPhieuNhap));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

       
        // =================== ThanhToan ===================
        // 1. Danh sach (kem thong tin bang cha de hien thi ten thay cho ma)
         public DbSet<ThanhToan> ThanhToans { get; set; }
        public List<ThanhToan> ThanhToan_DS()
        {
            var ds = ThanhToans.FromSqlRaw("EXEC ThanhToan_DS").ToList();
            foreach (var item in ds)
            {
                item.DonMua = DonMua_CT(item.MaDonMua);
                item.NguoiGhi = NguoiDung_CT(item.MaNguoiGhi);
            }
            return ds;
        }

        // 2. Chi tiet (kem thong tin bang cha)
        public ThanhToan? ThanhToan_CT(int ma)
        {
            var kq = ThanhToans.FromSqlRaw("EXEC ThanhToan_CT @MaThanhToan", new SqlParameter("@MaThanhToan", ma))
                .AsEnumerable().FirstOrDefault();
            if (kq != null)
            {
                kq.DonMua = DonMua_CT(kq.MaDonMua);
                kq.NguoiGhi = NguoiDung_CT(kq.MaNguoiGhi);
            }
            return kq;
        }

        // 3. Them
        public int ThanhToan_Them(ThanhToan n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThanhToan_Them";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NgayTra", n.NgayTra));
            cmd.Parameters.Add(new SqlParameter("@SoTien", n.SoTien));
            cmd.Parameters.Add(new SqlParameter("@HinhThuc", n.HinhThuc));
            cmd.Parameters.Add(new SqlParameter("@GhiChu", (object?)n.GhiChu ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiGhi", n.MaNguoiGhi));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 4. Sua
        public int ThanhToan_Sua(ThanhToan n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThanhToan_Sua";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaThanhToan", n.MaThanhToan));
            cmd.Parameters.Add(new SqlParameter("@NgayTra", n.NgayTra));
            cmd.Parameters.Add(new SqlParameter("@SoTien", n.SoTien));
            cmd.Parameters.Add(new SqlParameter("@HinhThuc", n.HinhThuc));
            cmd.Parameters.Add(new SqlParameter("@GhiChu", (object?)n.GhiChu ?? DBNull.Value));
            cmd.Parameters.Add(new SqlParameter("@MaDonMua", n.MaDonMua));
            cmd.Parameters.Add(new SqlParameter("@MaNguoiGhi", n.MaNguoiGhi));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // 5. Xoa
        public int ThanhToan_Xoa(ThanhToan n)
        {
            var cmd = Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "ThanhToan_Xoa";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@MaThanhToan", n.MaThanhToan));
            Database.OpenConnection();
            try { return cmd.ExecuteNonQuery(); }
            finally { Database.CloseConnection(); }
        }

        // =================== Dang nhap ===================
        //public NguoiDung? NguoiDung_TheoTen(string tenDangNhap)
        //{
        //    return NguoiDungs.FromSqlRaw("EXEC NguoiDung_TheoTen @TenDangNhap",
        //            new SqlParameter("@TenDangNhap", tenDangNhap))
        //        .AsEnumerable().FirstOrDefault();
        //}

        //public int NguoiDung_DoiMatKhau(byte ma, string matKhauMaHoa)
        //{
        //    var cmd = Database.GetDbConnection().CreateCommand();
        //    cmd.CommandText = "NguoiDung_DoiMatKhau";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@MaNguoiDung", ma));
        //    cmd.Parameters.Add(new SqlParameter("@MatKhauMaHoa", matKhauMaHoa));
        //    Database.OpenConnection();
        //    try { return cmd.ExecuteNonQuery(); }
        //    finally { Database.CloseConnection(); }
        //}
    }
}

    

