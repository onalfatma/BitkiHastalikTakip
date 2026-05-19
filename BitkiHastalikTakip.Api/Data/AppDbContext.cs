using BitkiHastalikTakip.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BitkiHastalikTakip.Api.Data
{
    // Entity Framework ile SQL Server arasındaki veritabanı bağlantı sınıfıdır.
    public class AppDbContext : DbContext
    {
        // Veritabanı bağlantı ayarları dışarıdan bu constructor ile alınır.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Bitki türlerinin tutulduğu tablo.
        public DbSet<Bitki> Bitkiler { get; set; }

        // Bitkilere bağlı hastalık türlerinin tutulduğu tablo.
        public DbSet<Hastalik> Hastaliklar { get; set; }

        // Sisteme eklenen hastalık vaka kayıtlarının tutulduğu tablo.
        public DbSet<DiseaseCase> DiseaseCases { get; set; }

        // Tablolar arası ilişkiler ve başlangıç verileri burada tanımlanır.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bir bitkinin birden fazla hastalığı olabilir.
            modelBuilder.Entity<Hastalik>()
                .HasOne(h => h.Bitki)
                .WithMany(b => b.Hastaliklar)
                .HasForeignKey(h => h.BitkiId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir hastalık vakası bir bitkiye bağlıdır.
            modelBuilder.Entity<DiseaseCase>()
                .HasOne(v => v.Bitki)
                .WithMany(b => b.DiseaseCases)
                .HasForeignKey(v => v.BitkiId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bir hastalık vakası bir hastalık türüne bağlıdır.
            modelBuilder.Entity<DiseaseCase>()
                .HasOne(v => v.Hastalik)
                .WithMany()
                .HasForeignKey(v => v.HastalikId)
                .OnDelete(DeleteBehavior.Restrict);

            // Başlangıç bitki verileri.
            modelBuilder.Entity<Bitki>().HasData(
                new Bitki { Id = 1, Ad = "Buğday" },
                new Bitki { Id = 2, Ad = "Domates" },
                new Bitki { Id = 3, Ad = "Mısır" },
                new Bitki { Id = 4, Ad = "Biber" }
            );

            // Başlangıç hastalık verileri.
            modelBuilder.Entity<Hastalik>().HasData(
                new Hastalik { Id = 1, Ad = "Sarı Pas", BitkiId = 1 },
                new Hastalik { Id = 2, Ad = "Septoria", BitkiId = 1 },
                new Hastalik { Id = 3, Ad = "Külleme", BitkiId = 1 },

                new Hastalik { Id = 4, Ad = "Erken Yanıklık", BitkiId = 2 },
                new Hastalik { Id = 5, Ad = "Geç Yanıklık", BitkiId = 2 },
                new Hastalik { Id = 6, Ad = "Bakteriyel Leke", BitkiId = 2 },

                new Hastalik { Id = 7, Ad = "Yaprak Lekesi", BitkiId = 3 },
                new Hastalik { Id = 8, Ad = "Kök Çürüklüğü", BitkiId = 3 },

                new Hastalik { Id = 9, Ad = "Antraknoz", BitkiId = 4 },
                new Hastalik { Id = 10, Ad = "Bakteriyel Solgunluk", BitkiId = 4 }
            );
        }
    }
}