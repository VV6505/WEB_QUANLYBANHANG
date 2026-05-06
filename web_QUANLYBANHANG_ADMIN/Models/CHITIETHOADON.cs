using System.ComponentModel.DataAnnotations;

namespace web_QUANLYBANHANG_ADMIN.Models
{
    public class CHITIETHOADON
    {
        public int MAHOADON { get; set; }
        public int MASANPHAM { get; set; }
        public int SOLUONG { get; set; }
        public decimal DONGIA { get; set; }
        public decimal THANHTIEN { get; set; }

        public string TENSANPHAM { get; set; }
        public string HINHANH { get; set; }
    }
}
