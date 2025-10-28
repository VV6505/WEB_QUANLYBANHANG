using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    [Table("PARTY")]
    public class PARTY
    {
        [Key]
        public decimal PARTY_ID { get; set; }

        [Required, StringLength(50)]
        public string? TYPE_OF_PARTY { get; set; }

        public int? DEPARTMENT_ID { get; set; }

        [StringLength(20)]
        public string? USERNAME { get; set; }

        [StringLength(20)]
        public string? PASSWORD { get; set; }

        [StringLength(300)]
        public string? USERNAME_H { get; set; }

        [StringLength(300)]
        public string? PASSWORD_H { get; set; }
    }
}
