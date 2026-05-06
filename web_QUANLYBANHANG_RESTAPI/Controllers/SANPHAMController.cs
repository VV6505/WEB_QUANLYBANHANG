using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_QUANLYBANHANG_RESTAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace web_QUANLYBANHANG_RESTAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SANPHAMController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SANPHAMController(AppDbContext context)
        {
            _context = context;
        }

        // POST api/SANPHAM
        [HttpPost]
        public async Task<ActionResult<SANPHAM>> Create(SANPHAM sp)
        {
            // Dòng code thêm sản phẩm mới vào context
            _context.SANPHAMs.Add(sp);
            // Dòng code lưu thay đổi vào cơ sở dữ liệu
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = sp.MASANPHAM }, sp);
        }

        // GET api/SANPHAM
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SANPHAM>>> GetAll()
        {
            // Dòng code truy vấn và trả về tất cả sản phẩm
            return await _context.SANPHAMs.ToListAsync();
        }

        // GET api/SANPHAM/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<SANPHAM>> GetById(int id)
        {
            // Dòng code tìm sản phẩm theo khóa chính (MASANPHAM)
            var sp = await _context.SANPHAMs.FindAsync(id);
            if (sp == null)
                return NotFound();

            return sp;
        }

        // PUT api/SANPHAM/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SANPHAM sp)
        {
            if (id != sp.MASANPHAM)
                return BadRequest();

            // Dòng code đánh dấu đối tượng là đã bị thay đổi
            _context.Entry(sp).State = EntityState.Modified;
            // Dòng code lưu thay đổi
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/SANPHAM/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            // Dòng code tìm sản phẩm cần xóa
            var sp = await _context.SANPHAMs.FindAsync(id);
            if (sp == null)
                return NotFound();

            // Dòng code xóa sản phẩm
            _context.SANPHAMs.Remove(sp);
            // Dòng code lưu thay đổi
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}