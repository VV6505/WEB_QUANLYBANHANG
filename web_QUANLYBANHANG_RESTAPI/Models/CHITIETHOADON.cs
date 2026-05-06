using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    [Table("tbCHITIETHOADON")]
    public class CHITIETHOADON
    {
        [Key, Column(Order = 0)]
        [ForeignKey(nameof(HOADON))]
        public int MAHOADON { get; set; }

        [Key, Column(Order = 1)]
        [ForeignKey(nameof(SANPHAM))]
        public int MASANPHAM { get; set; }

        [Required]
        [Column(TypeName = "numeric(18,0)")]
        public decimal SOLUONG { get; set; }

        [Required]
        [Column(TypeName = "numeric(18,0)")]
        public decimal DONGIA { get; set; }

        [NotMapped]
        public decimal THANHTIEN => SOLUONG * DONGIA;

        // ✅ Navigation
        public virtual HOADON? HOADON { get; set; }
        public virtual SANPHAM? SANPHAM { get; set; }
    }
}
