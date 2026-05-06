namespace web_QUANLYBANHANG_MVC01.Models
{
    public class CartItem
    {
        public SANPHAM SanPham { get; set; }
        public int SoLuong { get; set; }

        public decimal ThanhTien => (SanPham?.DONGIA ?? 0) * SoLuong;
    }
}
