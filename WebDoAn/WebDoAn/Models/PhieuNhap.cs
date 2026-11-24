using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDoAn.Models
{
    [Table("PhieuNhap")]
    public class PhieuNhap
    {
        [Key]
       
        [Display(Name = "Mã phiếu nhập")]
        public int MaPhieuNhap { get; set; }
        [DataType(DataType.Date)]
        [Display(Name = "Ngày nhận")]
        public DateTime NgayNhan { get; set; }
        [Required]
        [StringLength(30)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; }
        [Display(Name = "Mã đơn mua")]
        public int MaDonMua { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaDonMua")]
        public virtual DonMua? DonMua { get; set; }
        [Display(Name = "Mã người nhận")]
        public byte MaNguoiNhan { get; set; }
        // Khai bao bang cha de hien thi ten thay cho ma
        [ForeignKey("MaNguoiNhan")]
        [Display(Name = "Người nhận")]
        public virtual NguoiDung? NguoiNhan { get; set; }
    }
}
