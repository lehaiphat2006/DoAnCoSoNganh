using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("ChiTietDonMua")]
    public class ChiTietDonMua
    {
        [Key]
        [DisplayName("Mã Chi Tiết Đơn Mua ")]
        public int MaChiTietDonMua { get; set; }
        [DisplayName("Số Lượng Đặt ")]
        public int SoLuongDat { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Đơn Giá")]
        public decimal DonGia { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Thành Tiền ")]
        public decimal ThanhTien { get; set; }
        [DisplayName("Số Lượng Đã Nhận ")]
        public int SoLuongDaNhan { get; set; }
        [DisplayName("Mã Đơn Mua ")]
        public int MaDonMua { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaDonMua")]
        public virtual DonMua? DonMua { get; set; }
        [DisplayName("Mã Sản Phẩm ")]
        public int MaSanPham { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaSanPham")]
        public virtual SanPham? SanPham { get; set; }
    }
}
