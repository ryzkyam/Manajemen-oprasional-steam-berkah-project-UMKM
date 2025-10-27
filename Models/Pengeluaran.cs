namespace WebApplicationSteamMotor.Models
{
    public class Pengeluaran
    {
        public int Id { get; set; }
        public string Kategori { get; set; } = string.Empty;
        public decimal Jumlah { get; set; }
        public DateTime Tanggal { get; set; } = DateTime.Now;
        public string Deskripsi { get; set; } = string.Empty;
    }
}
