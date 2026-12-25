using ardakgulproje.Models;
using Microsoft.EntityFrameworkCore;

namespace ardakgulproje.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Demirbas> Demirbaslar { get; set; }
        public DbSet<Zimmet> Zimmetler { get; set; }
        public DbSet<ArizaKaydi> ArizaKayitlari { get; set; }
    }
}