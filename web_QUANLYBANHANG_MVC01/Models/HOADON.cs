using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_MVC01.Models
{
    [Table("tbHOADON")]
    public class HOADON
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MAHOADON { get; set; }

        [Required]
        public int MAKHACHHANG { get; set; }

        public DateTime NGAY { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TONGTIEN { get; set; }

        [StringLength(30)]
        public string TRANGTHAI { get; set; } = "CHUA_DUYET";

        public DateTime? NGAYDUYET { get; set; }

        [StringLength(50)]
        public string NGUOIDUYET { get; set; }

        // 🚀 Thêm liên kết chi tiết hóa đơn (nếu có bảng CHITIETHOADON)
        public virtual ICollection<CHITIETHOADON> CHITIETHOADONs { get; set; }
    }
}
