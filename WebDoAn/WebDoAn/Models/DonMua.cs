using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("DonMua")]
    public class DonMua
    {
        [Key]
        [DisplayName("Mã Đơn Mua")]
        public int MaDonMua { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Ngày Lập")]
        public DateTime NgayLap { get; set; }
        [DataType(DataType.Date)]
        [DisplayName("Ngày Dự Kiến Giao")]
        public DateTime? NgayDuKienGiao { get; set; }
        [Required]
        [StringLength(30)]
        [DisplayName("Trạng Thái")]
        public string TrangThai { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [DisplayName("Tổng Tiền ")]
        public decimal TongTien { get; set; }
        [DisplayName("Mã Nhà Cung Cấp")]
        public int MaNhaCungCap { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaNhaCungCap")]
        public virtual NhaCungCap? NhaCungCap { get; set; }
        [DisplayName("Mã Người Lập")]
        public byte MaNguoiLap { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaNguoiLap")]
        public virtual NguoiDung? NguoiLap { get; set; }
    }
}
