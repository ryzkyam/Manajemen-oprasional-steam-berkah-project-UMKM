using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplicationSteamMotor.Models
{
    // Pastikan Anda juga punya enum KategoriMotor di tempat yang benar
    // public enum KategoriMotor { Small, Medium, Large }

    public class Transaksi
    {
        [Key]
        public int Id { get; set; }

        public DateTime Tanggal { get; set; } = DateTime.Now;

        public string Layanan { get; set; } = string.Empty;

        public decimal Total { get; set; }

        // Foreign Key
        public int MotorId { get; set; }
        
        // PERBAIKAN: Dibuat nullable (?) agar validasi POST berhasil (tidak wajib di JSON)
        public Motor? MotorTerkait { get; set; } 

        // Foreign Key
        public int KaryawanId { get; set; }
        
        // PERBAIKAN: Dibuat nullable (?) agar validasi POST berhasil (tidak wajib di JSON)
        public Karyawan? KaryawanTerkait { get; set; } 

        // Metode Bisnis (Memastikan logika menggunakan objek yang dimuat dari Controller)
        public void HitungTotal()
        {
            // Pengecekan Null sangat penting di sini, karena Controller yang bertanggung jawab memuat data
            if (MotorTerkait == null)
            {
                throw new InvalidOperationException("MotorTerkait belum dimuat. Tidak bisa menghitung Total.");
            }
            Total = GetTarifMotor(MotorTerkait.Kategori);
        }

        public decimal GetPendapatanOwner()
        {
            if (MotorTerkait == null)
            {
                throw new InvalidOperationException("MotorTerkait belum dimuat.");
            }
            return GetStoranMotor(MotorTerkait.Kategori);
        }

        public decimal GetPendapatanKaryawan()
        {
            return Total - GetPendapatanOwner();
        }

        private decimal GetTarifMotor(KategoriMotor kategori)
        {
            return kategori switch
            {
                KategoriMotor.Small => 15000m,
                KategoriMotor.Medium => 20000m,
                KategoriMotor.Large => 25000m,
                _ => 0m
            };
        }

        private decimal GetStoranMotor(KategoriMotor kategori)
        {
            return kategori switch
            {
                KategoriMotor.Small => 9000m,
                KategoriMotor.Medium => 12000m,
                KategoriMotor.Large => 12000m,
                _ => 0m
            };
        }
    }
}