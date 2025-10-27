using System.Linq;
using System.Collections.Generic;
using WebApplicationSteamMotor.Models;

namespace WebApplicationSteamMotor.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed motor
            if (!context.Motors.Any())
            {
                var motors = new List<Motor>
                {
                    new Motor { Kategori = KategoriMotor.Small, Tarif = 15000m },
                    new Motor { Kategori = KategoriMotor.Medium, Tarif = 20000m },
                    new Motor { Kategori = KategoriMotor.Large, Tarif = 25000m }
                };
                context.Motors.AddRange(motors);
                context.SaveChanges();
            }

            // Seed karyawan
            if (!context.Karyawans.Any())
            {
                var karyawans = new List<Karyawan>
                {
                    new Karyawan { Nama = "Ucok", NoTelp = "081234567890" },
                    new Karyawan { Nama = "Farid", NoTelp = "081298765432" }
                };
                context.Karyawans.AddRange(karyawans);
                context.SaveChanges();
            }

            // Seed user admin
            if (!context.Users.Any())
            {
                var admin = new User
                {
                    Username = "admin",
                    Password = "admin123"
                };
                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }
}

git remote add origin https://github.com/ryzkyam/Manajemen-oprasional-steam-berkah-project-UMKM.git