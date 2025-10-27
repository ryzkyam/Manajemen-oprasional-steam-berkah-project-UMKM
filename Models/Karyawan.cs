using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace WebApplicationSteamMotor.Models
{
    public class Karyawan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nama { get; set; } = string.Empty; // default agar non-nullable aman

        [StringLength(50)]
        public string Posisi { get; set; } = "Operator"; // default value

        [StringLength(20)]
        public string NoTelp { get; set; } = string.Empty; // default value

        // Relasi opsional
        public ICollection<Transaksi> Transaksis { get; set; } = new List<Transaksi>(); // inisialisasi koleksi
    }
}
