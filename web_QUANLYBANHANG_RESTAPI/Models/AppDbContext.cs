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
        public DbSet<GIOHANG> GIOHANGs { get; set; }
        public DbSet<CHITIETGIOHANG> CHITIETGIOHANGs { get; set; }
        public DbSet<HOADON> HOADONs { get; set; }
        public DbSet<CHITIETHOADON> CHITIETHOADONs { get; set; }
        public DbSet<tbDanhMuc> tbDANHMUC { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SANPHAM>().ToTable("tbSANPHAM");
            modelBuilder.Entity<PARTY>().ToTable("PARTY");
            modelBuilder.Entity<GIOHANG>().ToTable("tbGIOHANG");
            modelBuilder.Entity<CHITIETGIOHANG>().ToTable("tbCHITIETGIOHANG");
            modelBuilder.Entity<CHITIETGIOHANG>().HasKey(x => new { x.MAGIOHANG, x.MASANPHAM });
            modelBuilder.Entity<HOADON>().ToTable("tbHOADON");
            modelBuilder.Entity<CHITIETHOADON>().ToTable("tbCHITIETHOADON");
            modelBuilder.Entity<CHITIETHOADON>().HasKey(c => new { c.MAHOADON, c.MASANPHAM });
        }
    }
}
