using Microsoft.EntityFrameworkCore;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Daftar tabel (Entity)
        public DbSet<User> Users { get; set; }
        public DbSet<Barang> Barangs { get; set; }
        public DbSet<Karyawan> Karyawans { get; set; }
        public DbSet<Motor> Motors { get; set; }
        public DbSet<Transaksi> Transaksis { get; set; }
        public DbSet<PengeluaranHarian> PengeluaranHarians { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Konfigurasi Relasi Transaksi (Menggunakan properti baru)
            
            // Relasi Transaksi ke Motor
            modelBuilder.Entity<Transaksi>()
                // DIKOREKSI: Menggunakan MotorTerkait (nama properti baru)
                .HasOne(t => t.MotorTerkait) 
                .WithMany()
                .HasForeignKey(t => t.MotorId)
                .OnDelete(DeleteBehavior.Cascade); 

            // Relasi Transaksi ke Karyawan
            modelBuilder.Entity<Transaksi>()
                // DIKOREKSI: Menggunakan KaryawanTerkait (nama properti baru)
                .HasOne(t => t.KaryawanTerkait) 
                .WithMany()
                .HasForeignKey(t => t.KaryawanId)
                .OnDelete(DeleteBehavior.Restrict); 

            
            // 2. Mengatasi Peringatan Decimal (HasPrecision)
            // Konfigurasi ini sudah benar.
            
            modelBuilder.Entity<Transaksi>()
                .Property(t => t.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Barang>()
                .Property(b => b.Harga)
                .HasPrecision(18, 2);
            
            modelBuilder.Entity<Motor>()
                .Property(m => m.Tarif)
                .HasPrecision(18, 2);
                
            modelBuilder.Entity<PengeluaranHarian>()
                .Property(p => p.Jumlah)
                .HasPrecision(18, 2);
        }
    }
}