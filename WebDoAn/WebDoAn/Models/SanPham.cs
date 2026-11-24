using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        [DisplayName("Mã Sản Phẩm")]
        public int MaSanPham { get; set; }
        [Required]
        [StringLength(200)]
        [DisplayName("Tên Sản Phẩm")]
        public string TenSanPham { get; set; }
        [StringLength(500)]
        [DisplayName("Mô Tả")]
        public string? MoTa { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Giá Nhập Tham Khảo")]
        public decimal GiaNhapThamKhao { get; set; }
        [DisplayName("Số Lượng Tồn")]
        public int SoLuongTon { get; set; }
        [DisplayName("Mức Tồn Tối Thiểu")]
        public int MucTonToiThieu { get; set; }
        [Required]
        [StringLength(30)]
        [DisplayName("Trạng Thái")]
        public string TrangThai { get; set; }
        [DisplayName("Mã Loại Hàng")]
        public byte MaLoaiHang { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaLoaiHang")]
        public virtual LoaiHang? LoaiHang { get; set; }
        [DisplayName("Mã Thương Hiệu")]
        public byte MaThuongHieu { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaThuongHieu")]
        public virtual ThuongHieu? ThuongHieu { get; set; }
        [DisplayName("Mã Đơn Vị Tính")]
        public byte MaDonViTinh { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaDonViTinh")]
        public virtual DonViTinh? DonViTinh { get; set; }
    }
}
