using Domain.Entitiys;
using Microsoft.EntityFrameworkCore;


namespace Infrastcture.Persistence 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

       
        public DbSet<basvurular> Basvurular { get; set; }
        public DbSet<Noktalar> Noktalar { get; set; }

        public DbSet<Users> Users { get; set; }

        public DbSet<Tahsisatlar> tahsisatlar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // pgAdmin'de mevcut olan tabloların adları migration'daki varsayılan
            // çoğul adlardan farklıdır; eşlemeyi açıkça tanımlıyoruz.
            modelBuilder.Entity<Users>().ToTable("Users");
            modelBuilder.Entity<Noktalar>().ToTable("Noktalar");
            modelBuilder.Entity<basvurular>().ToTable("Basvurular");
            modelBuilder.Entity<Tahsisatlar>().ToTable("Tahsisatlar");
            modelBuilder.Entity<basvurular>()
                .Property(basvuru => basvuru.firmaId)
                .HasColumnName("firma_id");

            // Eski entity'de kalan tek-gün alanı mevcut PostgreSQL şemasında yok.
            // Başvuru tarih aralığı baslangic_tarihi ve bitis_tarihi ile tutulur.
            modelBuilder.Entity<basvurular>()
                .Ignore(basvuru => basvuru.tarih);
        }
    }
}
