using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("ChiTietPhieuNhap")]
    public class ChiTietPhieuNhap
    {
        [Key]
        
        [Display(Name = "Mã chi tiết phiếu nhập")]
        public int MaChiTietPhieuNhap { get; set; }
        [Display(Name = "Số lượng nhận")]
        public int SoLuongNhan { get; set; }
        [Display(Name = "Mã phiếu nhập")]
        public int MaPhieuNhap { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaPhieuNhap")]
        public virtual PhieuNhap? PhieuNhap { get; set; }
        [Display(Name = "Mã chi tiết đơn mua")]
        public int MaChiTietDonMua { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaChiTietDonMua")]
        public virtual ChiTietDonMua? ChiTietDonMua { get; set; }
    }
}
