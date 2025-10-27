using System.ComponentModel.DataAnnotations;

namespace WebApplicationSteamMotor.Models
{
    public class Barang
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama barang wajib diisi")]
        [StringLength(100)]
        public string NamaBarang { get; set; } = string.Empty; // default agar non-nullable aman

        [Range(0, int.MaxValue, ErrorMessage = "Jumlah stok tidak boleh negatif")]
        public int JumlahStock { get; set; } = 0; // default aman

        [StringLength(50)]
        public string Kategori { get; set; } = string.Empty; // default aman

        [Range(0, double.MaxValue, ErrorMessage = "Harga tidak boleh negatif")]
        public decimal Harga { get; set; } = 0; // default aman
    }
}
