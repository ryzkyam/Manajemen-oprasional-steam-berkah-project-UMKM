using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KaryawanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KaryawanController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Karyawan
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Karyawan>>> GetKaryawans()
        {
            return await _context.Karyawans.ToListAsync();
        }

        // GET: api/Karyawan/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Karyawan>> GetKaryawan(int id)
        {
            var karyawan = await _context.Karyawans.FindAsync(id);
            if (karyawan == null)
                return NotFound();
            return karyawan;
        }

        // POST: api/Karyawan
        [HttpPost]
        public async Task<ActionResult<Karyawan>> CreateKaryawan(Karyawan karyawan)
        {
            _context.Karyawans.Add(karyawan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetKaryawan), new { id = karyawan.Id }, karyawan);
        }

        // PUT: api/Karyawan/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateKaryawan(int id, Karyawan karyawan)
        {
            if (id != karyawan.Id)
                return BadRequest();

            var existing = await _context.Karyawans.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Nama = karyawan.Nama;
            existing.Posisi = karyawan.Posisi;
            existing.NoTelp = karyawan.NoTelp;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Karyawan/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKaryawan(int id)
        {
            var karyawan = await _context.Karyawans.FindAsync(id);
            if (karyawan == null)
                return NotFound();

            _context.Karyawans.Remove(karyawan);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
