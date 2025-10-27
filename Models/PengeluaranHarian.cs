using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationSteamMotor.Models
{
    public class PengeluaranHarian
    {
        [Key]
        public int Id { get; set; }

        public DateTime Tanggal { get; set; } = DateTime.Today;

        [Required]
        public string Keterangan { get; set; } = string.Empty; // default kosong
      // misal "Sabun", "Token"

        [Range(0, double.MaxValue)]
        public decimal Jumlah { get; set; } // biaya pengeluaran
    }
}
