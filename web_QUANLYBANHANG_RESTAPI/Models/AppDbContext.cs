using Microsoft.EntityFrameworkCore;

namespace web_QUANLYBANHANG_RESTAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<SANPHAM> SANPHAMs { get; set; }
        public DbSet<PARTY> PARTYs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SANPHAM>().ToTable("tbSANPHAM");
            modelBuilder.Entity<PARTY>().ToTable("PARTY");
        }
    }
}
