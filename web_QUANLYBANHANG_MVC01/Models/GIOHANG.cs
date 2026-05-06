using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_MVC01.Models
{
    [Table("tbGIOHANG")]
    public class GIOHANG
    {
        [Key]
        [JsonProperty("magiohang")]
        public int MAGIOHANG { get; set; }

        [Required]
        [JsonProperty("makhachhang")]
        public int MAKHACHHANG { get; set; }

        [JsonProperty("ngaytao")]
        public DateTime NGAYTAO { get; set; } = DateTime.Now;

        [StringLength(30)]
        [JsonProperty("trangthai")]
        public string TRANGTHAI { get; set; } = "CHUA_THANH_TOAN";

        // ánh xạ với danh sách chi tiết giỏ hàng từ JSON trả về "chitietgiohangs"
        [JsonProperty("chitietgiohangs")]
        public virtual ICollection<CHITIETGIOHANG> CHITIETGIOHANGs { get; set; } = new List<CHITIETGIOHANG>();
    }
}
