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

        // -------------------------- //
        // DÙNG GET ĐỂ XÁC THỰC TÀI KHOẢN
        // (API trả về JSON với username và type/camelCase)
        // -------------------------- //
        [HttpGet]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return BadRequest("Thiếu thông tin đăng nhập.");

            var user = _context.PARTYs.FirstOrDefault(u =>
                u.USERNAME == username && u.PASSWORD == password);

            if (user == null)
                return Unauthorized("Sai tên đăng nhập hoặc mật khẩu.");

            // API trả về JSON (sử dụng camelCase mặc định: username, type)
            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                Username = user.USERNAME, // Sẽ được serialize thành "username"
                Type = user.TYPE_OF_PARTY // Sẽ được serialize thành "type"
            });
        }
    }
}