using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_MVC01.Models
{
    [Table("tbCHITIETGIOHANG")]
    public class CHITIETGIOHANG
    {
        [Key, Column(Order = 0)]
        [JsonProperty("magiohang")]
        public int MAGIOHANG { get; set; }

        [Key, Column(Order = 1)]
        [JsonProperty("masanpham")]
        public int MASANPHAM { get; set; }

        [Required]
        [JsonProperty("soluong")]
        public int SOLUONG { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [JsonProperty("dongia")]
        public decimal DONGIA { get; set; }

        [JsonProperty("thanhtien")]
        [NotMapped]
        public decimal THANHTIEN => SOLUONG * DONGIA;

        [ForeignKey("MAGIOHANG")]
        public virtual GIOHANG GIOHANG { get; set; }

        [ForeignKey("MASANPHAM")]
        public virtual SANPHAM SANPHAM { get; set; }
    }
}
