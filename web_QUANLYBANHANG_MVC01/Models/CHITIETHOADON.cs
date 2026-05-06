using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_MVC01.Models
{
    [Table("tbCHITIETHOADON")]
    public class CHITIETHOADON
    {
        [Key, Column(Order = 0)]
        [JsonProperty("mahoadon")]
        public int MAHOADON { get; set; }

        [Key, Column(Order = 1)]
        [JsonProperty("masanpham")]
        public int MASANPHAM { get; set; }

        [Required]
        [JsonProperty("soluong")]
        public int SOLUONG { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [JsonProperty("dongia")]
        public decimal DONGIA { get; set; }

        [NotMapped]
        [JsonProperty("thanhtien")]
        public decimal THANHTIEN { get; set; }

        [ForeignKey(nameof(MAHOADON))]
        public virtual HOADON HOADON { get; set; }

        [ForeignKey(nameof(MASANPHAM))]
        public virtual SANPHAM SANPHAM { get; set; }

        // ✅ Nhận từ API (không trùng)
        [NotMapped]
        [JsonProperty("tensanpham")]
        public string TENSANPHAM { get; set; }

        [NotMapped]
        [JsonProperty("hinhanh")]
        public string HINHANH { get; set; }
    }
}
