using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Data;
using WebApplicationSteamMotor.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WebApplicationSteamMotor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaporanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LaporanController(AppDbContext context)
        {
            _context = context;
        }

        // ============================
        // 1️⃣ PENDAPATAN HARIAN
        // ============================
        [HttpGet("pendapatan-harian")]
        public async Task<IActionResult> PendapatanHarian()
        {
            var tanggal = DateTime.Today;

            var transaksiHariIni = await _context.Transaksis
                .Include(t => t.MotorTerkait)
                .Include(t => t.KaryawanTerkait)
                .Where(t => t.Tanggal.Date == tanggal)
                .ToListAsync();

            if (transaksiHariIni.Count == 0)
            {
                return Ok(new
                {
                    Tanggal = tanggal.ToString("yyyy-MM-dd"),
                    LaporanPerKaryawan = new List<object>(),
                    TotalKeseluruhan = new
                    {
                        TotalMotor = 0,
                        TotalPendapatan = 0m,
                        TotalStoran = 0m,
                        TotalJasaKaryawan = 0m
                    }
                });
            }

            var laporanPerKaryawan = transaksiHariIni
                .GroupBy(t => t.KaryawanId)
                .Select(g => new
                {
                    KaryawanId = g.Key,
                    NamaKaryawan = g.First().KaryawanTerkait?.Nama ?? "Unknown",
                    TotalMotor = g.Count(),
                    TotalPendapatan = g.Sum(t => t.Total),
                    TotalStoran = g.Sum(t => t.GetPendapatanOwner()),
                    TotalJasaKaryawan = g.Sum(t => t.GetPendapatanKaryawan())
                })
                .ToList();

            var totalHariIni = new
            {
                TotalMotor = laporanPerKaryawan.Sum(u => u.TotalMotor),
                TotalPendapatan = laporanPerKaryawan.Sum(u => u.TotalPendapatan),
                TotalStoran = laporanPerKaryawan.Sum(u => u.TotalStoran),
                TotalJasaKaryawan = laporanPerKaryawan.Sum(u => u.TotalJasaKaryawan)
            };

            return Ok(new
            {
                Tanggal = tanggal.ToString("yyyy-MM-dd"),
                LaporanPerKaryawan = laporanPerKaryawan,
                TotalKeseluruhan = totalHariIni
            });
        }

        // ============================
        // 2️⃣ PENGELUARAN HARIAN
        // ============================
        [HttpGet("pengeluaran-harian")]
        public async Task<IActionResult> PengeluaranHarian()
        {
            var tanggal = DateTime.Today;

            var pengeluaranHariIni = await _context.PengeluaranHarians
                .Where(p => p.Tanggal.Date == tanggal)
                .ToListAsync();

            var totalPengeluaran = pengeluaranHariIni.Sum(p => p.Jumlah);

            return Ok(new
            {
                Tanggal = tanggal.ToString("yyyy-MM-dd"),
                Pengeluaran = pengeluaranHariIni,
                TotalPengeluaranHariIni = totalPengeluaran
            });
        }

        // ============================
        // 3️⃣ PENGELUARAN TOTAL (SEMUA HARI)
        // ============================
        [HttpGet("pengeluaran-total")]
        public async Task<IActionResult> PengeluaranTotal()
        {
            var semuaPengeluaran = await _context.PengeluaranHarians.ToListAsync();
            var totalKeseluruhan = semuaPengeluaran.Sum(p => p.Jumlah);

            return Ok(new
            {
                TotalKeseluruhanPengeluaran = totalKeseluruhan
            });
        }

        // ============================
        // 4️⃣ TAMBAH PENGELUARAN
        // ============================
        [HttpPost("pengeluaran-harian")]
        public async Task<IActionResult> TambahPengeluaran(PengeluaranHarian pengeluaran)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (pengeluaran.Tanggal == default)
            {
                pengeluaran.Tanggal = DateTime.Now;
            }

            _context.PengeluaranHarians.Add(pengeluaran);
            await _context.SaveChangesAsync();

            return Ok(pengeluaran);
        }
    }
}
