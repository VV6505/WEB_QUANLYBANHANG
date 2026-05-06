using Microsoft.AspNetCore.Mvc;
using web_QUANLYBANHANG_RESTAPI.Models;
using System.Linq;

namespace web_QUANLYBANHANG_RESTAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------------
        // XÁC THỰC TÀI KHOẢN NGƯỜI DÙNG
        // GET api/Login?username=...&password=...
        // --------------------------
        [HttpGet]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return BadRequest("Thiếu thông tin đăng nhập.");

            // Dòng code truy vấn bảng PARTYs để tìm người dùng khớp với username và password
            var user = _context.PARTYs.FirstOrDefault(u =>
                u.USERNAME == username && u.PASSWORD == password);

            if (user == null)
                return Unauthorized("Sai tên đăng nhập hoặc mật khẩu.");

            // Dòng code trả về thông tin người dùng bao gồm PARTY_ID (dùng cho MAKHACHHANG) và TYPE_OF_PARTY
            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                Username = user.USERNAME,
                Type = user.TYPE_OF_PARTY,
                Party_ID = user.PARTY_ID
            });
        }
    }
}