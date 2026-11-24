using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("ThanhToan")]
    public class ThanhToan
    {
        [Key]
        
        [Display(Name = "Mã thanh toán")]
        public int MaThanhToan { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Ngày trả")]
        public DateTime NgayTra { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Số tiền")]
        public decimal SoTien { get; set; }
        [Required]
        [StringLength(30)]
        [Display(Name = "Hình thức")]
        public string HinhThuc { get; set; }
        [StringLength(255)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
        [Display(Name = "Mã đơn mua")]
        public int MaDonMua { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaDonMua")]
        public virtual DonMua? DonMua { get; set; }
        [Display(Name = "Mã người ghi")]
        public byte MaNguoiGhi { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaNguoiGhi")]
        [Display(Name = "Người ghi")]
        public virtual NguoiDung? NguoiGhi { get; set; }
    }
}

