using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MotorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Motor>>> GetMotors()
        {
            return await _context.Motors.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Motor>> GetMotor(int id)
        {
            var motor = await _context.Motors.FindAsync(id);
            if (motor == null) return NotFound();
            return motor;
        }

        [HttpPost]
        public async Task<ActionResult<Motor>> CreateMotor(Motor motor)
        {
            _context.Motors.Add(motor);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMotor), new { id = motor.Id }, motor);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMotor(int id, Motor motor)
        {
            if (id != motor.Id) return BadRequest();

            var existing = await _context.Motors.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Kategori = motor.Kategori;
            existing.Tarif = motor.Tarif;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotor(int id)
        {
            var motor = await _context.Motors.FindAsync(id);
            if (motor == null) return NotFound();

            _context.Motors.Remove(motor);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
