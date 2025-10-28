using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    [Table("tbSANPHAM")]
    public class SANPHAM
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MASANPHAM { get; set; }

        [StringLength(200)]
        public string? TENSANPHAM { get; set; }

        // numeric(18,0) -> dùng decimal để mapping chính xác
        [Column(TypeName = "numeric(18,0)")]
        public decimal? DONGIA { get; set; }

        [Column(TypeName = "numeric(18,0)")]
        public decimal? SOLUONG { get; set; }

        [StringLength(50)]
        public string? HINHANH { get; set; }

        public string? MOTA { get; set; }

        public int? MADANHMUC { get; set; }
    }
}
