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
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        /* ======================================================
           1️⃣ LẤY DANH SÁCH HÓA ĐƠN THEO KHÁCH HÀNG
           GET api/Order/{makhach}
        ====================================================== */
        [HttpGet("{makhach}")]
        public async Task<IActionResult> GetOrdersByCustomer(int makhach)
        {
            // Dòng code truy vấn các hóa đơn theo MAKHACHHANG và sắp xếp theo ngày giảm dần
            var orders = await _context.Set<HOADON>()
                .Where(h => h.MAKHACHHANG == makhach)
                .OrderByDescending(h => h.NGAY)
                .ToListAsync();

            return Ok(orders);
        }

        /* ======================================================
           2️⃣ LẤY CHI TIẾT MỘT HÓA ĐƠN
           GET api/Order/detail/{mahoadon}
        ====================================================== */
        [HttpGet("detail/{mahoadon}")]
        public async Task<IActionResult> GetOrderDetail(int mahoadon)
        {
            // Dòng code truy vấn chi tiết hóa đơn, bao gồm (Include) thông tin SANPHAM
            var orderDetails = await _context.Set<CHITIETHOADON>()
                .Include(c => c.SANPHAM)
                .Where(c => c.MAHOADON == mahoadon)
                // Dòng code Select (chọn) các trường cần thiết, bao gồm tên và hình ảnh sản phẩm
                .Select(c => new
                {
                    c.MAHOADON,
                    c.MASANPHAM,
                    c.SOLUONG,
                    c.DONGIA,
                    c.THANHTIEN,
                    TENSANPHAM = c.SANPHAM.TENSANPHAM,
                    HINHANH = c.SANPHAM.HINHANH
                })
                .ToListAsync();

            if (!orderDetails.Any())
                return NotFound(new { Message = "Không tìm thấy chi tiết hóa đơn." });

            return Ok(orderDetails);
        }

        /* ======================================================
           3️⃣ LẤY THÔNG TIN MỘT HÓA ĐƠN (cho MVC hiển thị trạng thái)
           GET api/Order/single/{mahoadon}
        ====================================================== */
        [HttpGet("single/{mahoadon}")]
        public async Task<IActionResult> GetSingleOrder(int mahoadon)
        {
            // Dòng code tìm kiếm một hóa đơn đơn lẻ theo MAHOADON
            var order = await _context.Set<HOADON>()
                .FirstOrDefaultAsync(h => h.MAHOADON == mahoadon);

            if (order == null)
                return NotFound(new { Message = "Không tìm thấy hóa đơn." });

            return Ok(order);
        }

        /* ======================================================
           4️⃣ KHÁCH ĐẶT HÀNG → TẠO HÓA ĐƠN (CHƯA DUYỆT)
           POST api/Order/checkout/{makhach}
        ====================================================== */
        [HttpPost("checkout/{makhach}")]
        public async Task<IActionResult> Checkout(int makhach)
        {
            // Dòng code tìm giỏ hàng (GIOHANG) hợp lệ (CHUA_THANH_TOAN)
            var cart = await _context.Set<GIOHANG>()
                .Include(g => g.CHITIETGIOHANGs)
                .ThenInclude(ct => ct.SANPHAM)
                .FirstOrDefaultAsync(g =>
                    g.MAKHACHHANG == makhach &&
                    g.TRANGTHAI == "CHUA_THANH_TOAN"
                );

            if (cart == null)
                return BadRequest(new { Message = "Không tìm thấy giỏ hàng hợp lệ." });

            // Dòng code tính tổng tiền
            decimal tongtien = cart.CHITIETGIOHANGs.Sum(x => x.SOLUONG * x.DONGIA);

            // Dòng code tạo đối tượng HOADON mới
            var hoadon = new HOADON
            {
                MAKHACHHANG = makhach,
                NGAY = DateTime.Now,
                TONGTIEN = tongtien,
                TRANGTHAI = "DA_DAT_HANG" // khách vừa đặt, chưa thanh toán
            };

            // Dòng code thêm HOADON vào context
            _context.Set<HOADON>().Add(hoadon);
            // Dòng code lưu thay đổi để lấy MAHOADON tự sinh
            await _context.SaveChangesAsync();

            // Dòng code lặp qua chi tiết giỏ hàng và tạo CHITIETHOADON
            foreach (var item in cart.CHITIETGIOHANGs)
            {
                var cthd = new CHITIETHOADON
                {
                    MAHOADON = hoadon.MAHOADON,
                    MASANPHAM = item.MASANPHAM,
                    SOLUONG = item.SOLUONG,
                    DONGIA = item.DONGIA
                };
                _context.Set<CHITIETHOADON>().Add(cthd);
            }

            // Dòng code cập nhật trạng thái giỏ hàng
            cart.TRANGTHAI = "DA_DAT_HANG";
            _context.Update(cart);

            // Dòng code lưu các thay đổi CHITIETHOADON và GIOHANG
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Đặt hàng thành công! Đơn hàng đang chờ thanh toán.",
                hoadon.MAHOADON,
                hoadon.TRANGTHAI,
                hoadon.NGAY,
                hoadon.TONGTIEN
            });
        }

        /* ======================================================
           5️⃣ KHÁCH THANH TOÁN DEMO → GỬI ADMIN DUYỆT
           POST api/Order/pay/{mahoadon}
        ====================================================== */
        [HttpPost("pay/{mahoadon}")]
        public async Task<IActionResult> PayOrder(int mahoadon)
        {
            // Dòng code tìm hóa đơn cần cập nhật
            var order = await _context.Set<HOADON>()
                .FirstOrDefaultAsync(h => h.MAHOADON == mahoadon);

            if (order == null)
                return NotFound(new { Message = "Không tìm thấy hóa đơn." });

            // Dòng code cập nhật trạng thái
            order.TRANGTHAI = "DA_THANH_TOAN";
            order.NGAYDUYET = DateTime.Now; // Dùng NGAYDUYET để lưu thời điểm thanh toán demo

            // Dòng code lưu thay đổi
            _context.Update(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Thanh toán demo thành công! Đơn hàng đã gửi admin duyệt.",
                order.MAHOADON,
                order.TRANGTHAI,
                order.NGAYDUYET
            });
        }

        /* ======================================================
           6️⃣ ADMIN DUYỆT ĐƠN
           PUT api/Order/approve/{mahoadon}
        ====================================================== */
        [HttpPut("approve/{mahoadon}")]
        public async Task<IActionResult> ApproveOrder(int mahoadon)
        {
            // Dòng code tìm hóa đơn bằng Find (tìm theo khóa chính)
            var order = await _context.Set<HOADON>().FindAsync(mahoadon);
            if (order == null)
                return NotFound(new { Message = "Không tìm thấy hóa đơn." });

            // Dòng code cập nhật trạng thái, ngày duyệt và người duyệt
            order.TRANGTHAI = "DA_DUYET";
            order.NGAYDUYET = DateTime.Now;
            order.NGUOIDUYET = "Admin";

            // Dòng code lưu thay đổi
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Admin đã duyệt đơn hàng.",
                order.MAHOADON,
                order.NGAYDUYET
            });
        }

        /* ======================================================
           7️⃣ LẤY DANH SÁCH TẤT CẢ HÓA ĐƠN (cho Admin)
           GET api/Order/all
        ====================================================== */
        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrders()
        {
            // Dòng code truy vấn tất cả hóa đơn và sắp xếp theo ngày giảm dần
            var list = await _context.Set<HOADON>()
                .OrderByDescending(h => h.NGAY)
                .ToListAsync();

            return Ok(list);
        }

    }
}