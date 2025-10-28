using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_QUANLYBANHANG_RESTAPI.Models;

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

        [HttpPost]
        public async Task<ActionResult<SANPHAM>> Create(SANPHAM sp)
        {
            _context.SANPHAMs.Add(sp);   
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = sp.MASANPHAM }, sp);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SANPHAM>>> GetAll()
        {
            return await _context.SANPHAMs.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SANPHAM>> GetById(int id)
        {
            var sp = await _context.SANPHAMs.FindAsync(id);
            if (sp == null)
                return NotFound();

            return sp;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SANPHAM sp)
        {
            if (id != sp.MASANPHAM)
                return BadRequest();

            _context.Entry(sp).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sp = await _context.SANPHAMs.FindAsync(id);   
            if (sp == null)
                return NotFound();

            _context.SANPHAMs.Remove(sp);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
