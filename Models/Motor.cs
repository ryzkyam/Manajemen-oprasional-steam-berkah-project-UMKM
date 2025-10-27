using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationSteamMotor.Models
{
    public enum KategoriMotor
    {
        Small,
        Medium,
        Large
    }

    public class Motor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public KategoriMotor Kategori { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Tarif { get; set; }

        // Koleksi transaksi terkait
        public ICollection<Transaksi> Transaksis { get; set; } = new List<Transaksi>();
    }
}
