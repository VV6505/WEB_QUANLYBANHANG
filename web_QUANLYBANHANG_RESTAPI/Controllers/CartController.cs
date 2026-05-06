using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using web_QUANLYBANHANG_RESTAPI.Models;

namespace web_QUANLYBANHANG_RESTAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        // LẤY GIỎ HÀNG HIỆN TẠI CỦA KHÁCH
        // GET api/Cart/{makhach}
        [HttpGet("{makhach}")]
        public async Task<IActionResult> GetCart(int makhach)
        {
            // Dòng code tìm giỏ hàng có trạng thái "CHUA_THANH_TOAN" của khách
            var cart = await _context.GIOHANGs
                .FirstOrDefaultAsync(c => c.MAKHACHHANG == makhach && c.TRANGTHAI == "CHUA_THANH_TOAN");

            // Nếu chưa có giỏ, trả về cấu trúc rỗng
            if (cart == null)
            {
                return Ok(new
                {
                    MAGIOHANG = 0,
                    MAKHACHHANG = makhach,
                    NGAYTAO = (DateTime?)null,
                    TRANGTHAI = "CHUA_THANH_TOAN",
                    Items = new List<object>(),
                    Message = "Chưa có giỏ hàng nào."
                });
            }

            // Dòng code truy vấn chi tiết giỏ hàng
            var details = await _context.CHITIETGIOHANGs
                .Where(d => d.MAGIOHANG == cart.MAGIOHANG)
                .ToListAsync();


            return Ok(new
            {
                cart.MAGIOHANG,
                cart.MAKHACHHANG,
                cart.NGAYTAO,
                cart.TRANGTHAI,
                Items = details
            });
        }

        // THÊM HOẶC CẬP NHẬT SẢN PHẨM TRONG GIỎ
        // POST api/Cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] AddCartRequest model)
        {
            if (model == null || model.MAKHACHHANG <= 0)
                return BadRequest(new { Message = "Thiếu thông tin khách hàng." });

            // 1️⃣ Tìm hoặc tạo giỏ hàng
            // Dòng code tìm giỏ hàng hiện tại (CHUA_THANH_TOAN)
            var cart = await _context.GIOHANGs
                .FirstOrDefaultAsync(c => c.MAKHACHHANG == model.MAKHACHHANG && c.TRANGTHAI == "CHUA_THANH_TOAN");

            if (cart == null)
            {
                // Dòng code tạo GIOHANG mới nếu chưa tồn tại
                cart = new GIOHANG
                {
                    MAKHACHHANG = model.MAKHACHHANG,
                    NGAYTAO = DateTime.Now,
                    TRANGTHAI = "CHUA_THANH_TOAN"
                };
                _context.GIOHANGs.Add(cart);
                await _context.SaveChangesAsync();
            }

            // 2️⃣ Nếu có sản phẩm thì thêm hoặc cập nhật
            if (model.Item != null && model.Item.MASANPHAM > 0)
            {
                // Dòng code tìm chi tiết giỏ hàng đã tồn tại (nếu có)
                var existing = await _context.CHITIETGIOHANGs
                    .FirstOrDefaultAsync(x => x.MAGIOHANG == cart.MAGIOHANG && x.MASANPHAM == model.Item.MASANPHAM);

                if (existing != null)
                {
                    // Dòng code cập nhật số lượng và đơn giá
                    existing.SOLUONG += model.Item.SOLUONG;
                    existing.DONGIA = model.Item.DONGIA;
                }
                else
                {
                    // Dòng code thêm chi tiết giỏ hàng mới
                    _context.CHITIETGIOHANGs.Add(new CHITIETGIOHANG
                    {
                        MAGIOHANG = cart.MAGIOHANG,
                        MASANPHAM = model.Item.MASANPHAM,
                        SOLUONG = model.Item.SOLUONG,
                        DONGIA = model.Item.DONGIA
                    });
                }

                // Dòng code lưu chi tiết giỏ hàng
                await _context.SaveChangesAsync();
            }

            return Ok(new { Message = "Cập nhật giỏ hàng thành công.", MAGIOHANG = cart.MAGIOHANG });
        }

        // XÓA SẢN PHẨM KHỎI GIỎ
        // DELETE api/Cart/{magiohang}/{masanpham}
        [HttpDelete("{magiohang}/{masanpham}")]
        public async Task<IActionResult> RemoveItem(int magiohang, int masanpham)
        {
            // Dòng code tìm chi tiết giỏ hàng cần xóa
            var item = await _context.CHITIETGIOHANGs
                .FirstOrDefaultAsync(x => x.MAGIOHANG == magiohang && x.MASANPHAM == masanpham);

            if (item == null)
                return NotFound(new { Message = "Không tìm thấy sản phẩm trong giỏ." });

            // Dòng code xóa chi tiết giỏ hàng
            _context.CHITIETGIOHANGs.Remove(item);
            // Dòng code lưu thay đổi
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Đã xóa sản phẩm khỏi giỏ hàng." });
        }
    }

    // DTOs
    public class AddCartRequest
    {
        public int MAKHACHHANG { get; set; }
        public CartItem? Item { get; set; }
    }

    public class CartItem
    {
        public int MASANPHAM { get; set; }
        public int SOLUONG { get; set; }
        public decimal DONGIA { get; set; }
    }
}