using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    [Table("tbGIOHANG")]
    public class GIOHANG
    {
        [Key]
        public int MAGIOHANG { get; set; }

        [Required]
        public int MAKHACHHANG { get; set; }

        public DateTime NGAYTAO { get; set; } = DateTime.Now;

        [StringLength(30)]
        public string TRANGTHAI { get; set; } = "CHUA_THANH_TOAN";

        public virtual ICollection<CHITIETGIOHANG> CHITIETGIOHANGs { get; set; }
    }
}
