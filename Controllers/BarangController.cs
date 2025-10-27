using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BarangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BarangController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Barang
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Barang>>> GetBarangs()
        {
            return await _context.Barangs.ToListAsync();
        }

        // POST: api/Barang
        [HttpPost]
        public async Task<ActionResult<Barang>> CreateBarang(Barang barang)
        {
            _context.Barangs.Add(barang);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBarangs), new { id = barang.Id }, barang);
        }
    }
}
