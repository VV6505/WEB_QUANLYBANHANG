using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    [Table("tbCHITIETGIOHANG")]
    public class CHITIETGIOHANG
    {
        [Key, Column(Order = 0)]
        public int MAGIOHANG { get; set; }

        [Key, Column(Order = 1)]
        public int MASANPHAM { get; set; }

        [Required]
        public int SOLUONG { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DONGIA { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal THANHTIEN { get; set; }

        [ForeignKey("MAGIOHANG")]
        public virtual GIOHANG GIOHANG { get; set; }

        [ForeignKey("MASANPHAM")]
        public virtual SANPHAM SANPHAM { get; set; }
    }
}
