namespace WebDoAn.Models
{
    //public class BaoCao
    //{
    //}

        // ===== Cong no =====
        public class CongNoDon
        {
            public int MaDonMua { get; set; }
            public int MaNhaCungCap { get; set; }
            public string TenNhaCungCap { get; set; } = "";
            public DateTime NgayLap { get; set; }
            public string TrangThai { get; set; } = "";
            public decimal TongTien { get; set; }        // tong tien dat
            public decimal GiaTriDaNhan { get; set; }    // hang da nhan * don gia
            public decimal DaTra { get; set; }           // tong thanh toan
            public decimal ConNo => GiaTriDaNhan - DaTra;
        }

        public class CongNoNhaCungCap
        {
            public int MaNhaCungCap { get; set; }
            public string TenNhaCungCap { get; set; } = "";
            public int SoDon { get; set; }
            public decimal GiaTriDaNhan { get; set; }
            public decimal DaTra { get; set; }
            public decimal ConNo => GiaTriDaNhan - DaTra;
        }

        // ===== Bao cao thong ke =====
        public class BaoCaoThang
        {
            public int Thang { get; set; }
            public int SoDonMoi { get; set; }
            public decimal GiaTriNhan { get; set; }
        }

        public class BaoCaoNam
        {
            public int Nam { get; set; }
            public int SoDonMoi { get; set; }
            public decimal GiaTriNhan { get; set; }
        }

        public class BaoCaoSanPham
        {
            public int MaSanPham { get; set; }
            public string TenSanPham { get; set; } = "";
            public int SoLuong { get; set; }
            public decimal GiaTri { get; set; }
            public int SoLuongTon { get; set; }
            public int MucTonToiThieu { get; set; }
        }

        public class DonQuaHan
        {
            public int MaDonMua { get; set; }
            public string TenNhaCungCap { get; set; } = "";
            public DateTime NgayDuKienGiao { get; set; }
            public int SoNgayTre { get; set; }
            public int SoLuongConThieu { get; set; }
        }

        public class BaoCaoViewModel
        {
            public int Nam { get; set; }
            public List<int> CacNam { get; set; } = new();
            public List<BaoCaoThang> Thangs { get; set; } = new();
            public List<BaoCaoNam> TheoNam { get; set; } = new();
            public string SapXep { get; set; } = "soluong";
            public List<CongNoNhaCungCap> TheoNhaCungCap { get; set; } = new();
            public List<BaoCaoSanPham> NhapNhieu { get; set; } = new();
            public List<BaoCaoSanPham> DuoiTonToiThieu { get; set; } = new();
            public List<DonQuaHan> QuaHan { get; set; } = new();
            public decimal TongGiaTriNhan => Thangs.Sum(t => t.GiaTriNhan);
            public int TongSoDon => Thangs.Sum(t => t.SoDonMoi);
        }

        // ===== Lich su mua cua san pham =====
        public class LichSuMuaDong
        {
            public DateTime Ngay { get; set; }
            public int MaDonMua { get; set; }
            public string TenNhaCungCap { get; set; } = "";
            public string TrangThai { get; set; } = "";
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
        }

        public class SoSanhGia
        {
            public string TenNhaCungCap { get; set; } = "";
            public int SoLanMua { get; set; }
            public decimal GiaThapNhat { get; set; }
            public decimal GiaCaoNhat { get; set; }
            public decimal GiaGanNhat { get; set; }
        }

        public class LichSuMuaViewModel
        {
            public SanPham? SanPham { get; set; }
            public List<LichSuMuaDong> Dong { get; set; } = new();
            public List<SoSanhGia> SoSanh { get; set; } = new();
        }
}


