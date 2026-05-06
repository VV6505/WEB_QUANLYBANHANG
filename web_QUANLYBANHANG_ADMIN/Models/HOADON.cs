using System;
using System.Collections.Generic;

namespace web_QUANLYBANHANG_ADMIN.Models
{
    public class HOADON
    {
        public int MAHOADON { get; set; }
        public int? MAKHACHHANG { get; set; }
        public DateTime? NGAY { get; set; }
        public decimal? TONGTIEN { get; set; }
        public string TRANGTHAI { get; set; }
        public DateTime? NGAYDUYET { get; set; }
        public string NGUOIDUYET { get; set; }

        public virtual List<CHITIETHOADON> CHITIETHOADONs { get; set; }
    }
}
