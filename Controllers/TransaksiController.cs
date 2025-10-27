using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaksiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransaksiController(AppDbContext context)
        {
            _context = context;
        }
        
        // --- GET ALL & GET BY ID (Memuat relasi menggunakan MotorTerkait/KaryawanTerkait) ---

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaksi>>> GetTransaksis()
        {
            return await _context.Transaksis
                .Include(t => t.MotorTerkait) // Menggunakan nama properti baru
                .Include(t => t.KaryawanTerkait) // Menggunakan nama properti baru
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaksi>> GetTransaksi(int id)
        {
            var transaksi = await _context.Transaksis
                .Include(t => t.MotorTerkait)
                .Include(t => t.KaryawanTerkait)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaksi == null)
            {
                return NotFound();
            }

            return transaksi;
        }

        // --- POST (Logika Kunci: Memuat FK ke objek navigasi sebelum HitungTotal) ---

        [HttpPost]
        public async Task<ActionResult<Transaksi>> PostTransaksi(Transaksi transaksi)
        {
            if (!ModelState.IsValid)
            {
                // Ini seharusnya sekarang lulus karena properti navigasi dibuat nullable
                return BadRequest(ModelState);
            }

            // PERBAIKAN KRUSIAL: Memuat objek terkait secara manual
            
            // 1. Ambil Motor dari database berdasarkan MotorId yang dikirim
            var motor = await _context.Motors.FindAsync(transaksi.MotorId);
            if (motor == null)
            {
                return NotFound($"Motor dengan ID {transaksi.MotorId} tidak ditemukan.");
            }

            // 2. Ambil Karyawan dari database berdasarkan KaryawanId yang dikirim
            var karyawan = await _context.Karyawans.FindAsync(transaksi.KaryawanId);
            if (karyawan == null)
            {
                return NotFound($"Karyawan dengan ID {transaksi.KaryawanId} tidak ditemukan.");
            }

            // 3. Pasang objek yang dimuat ke properti navigasi
            transaksi.MotorTerkait = motor;
            transaksi.KaryawanTerkait = karyawan;

            // 4. Hitung Total (Sekarang aman karena MotorTerkait sudah terisi)
            try
            {
                transaksi.HitungTotal();
            }
            catch (InvalidOperationException ex)
            {
                // Fallback error, seharusnya tidak terjadi jika kode di atas benar
                return BadRequest(new { error = ex.Message });
            }

            // 5. Simpan transaksi
            _context.Transaksis.Add(transaksi);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaksi), new { id = transaksi.Id }, transaksi);
        }

        // --- PUT, DELETE, dll. (Pastikan mereka juga diperbarui jika Anda menggunakannya) ---
        // Anda perlu memastikan metode PUT/Update juga memuat objek yang diperlukan
        
        // [Tambahkan metode PUT, DELETE, dan lainnya di sini...]
    }
}