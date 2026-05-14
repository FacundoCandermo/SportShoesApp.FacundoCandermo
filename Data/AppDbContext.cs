using Microsoft.EntityFrameworkCore;
using SportShoesApp.Entities;

namespace SportShoesApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Sport> Sports { get; set; }
        public DbSet<Size> Sizes { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Shoe> Shoes { get; set; }
        public DbSet<ShoeSize> ShoeSizes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Brand
            modelBuilder.Entity<Brand>(entity =>
            {
                entity.HasKey(b => b.BrandId);
                entity.Property(b => b.BrandName).IsRequired().HasMaxLength(50);
                entity.HasIndex(b => b.BrandName).IsUnique();
                entity.Property(b => b.Active).HasDefaultValue(false);
            });

            // Sport
            modelBuilder.Entity<Sport>(entity =>
            {
                entity.HasKey(s => s.SportId);
                entity.Property(s => s.SportName).IsRequired().HasMaxLength(20);
                entity.HasIndex(s => s.SportName).IsUnique();
                entity.Property(s => s.Active).HasDefaultValue(false);
            });

            // Size
            modelBuilder.Entity<Size>(entity =>
            {
                entity.HasKey(s => s.SizeId);
                entity.Property(s => s.SizeNumber).HasColumnType("decimal(3,1)").IsRequired();
            });

            // Genre
            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(g => g.GenreId);
                entity.Property(g => g.GenreName).IsRequired().HasMaxLength(10);
                entity.HasIndex(g => g.GenreName).IsUnique();
            });

            // Shoe
            modelBuilder.Entity<Shoe>(entity =>
            {
                entity.HasKey(s => s.ShoeId);
                entity.Property(s => s.Model).IsRequired().HasMaxLength(150);
                entity.Property(s => s.Description).IsRequired();
                entity.Property(s => s.Price).HasColumnType("decimal(10,2)").IsRequired();

                entity.HasOne(s => s.Brand)
                      .WithMany(b => b.Shoes)
                      .HasForeignKey(s => s.BrandId);

                entity.HasOne(s => s.Sport)
                      .WithMany(sp => sp.Shoes)
                      .HasForeignKey(s => s.SportId);

                entity.HasOne(s => s.Genre)
                      .WithMany(g => g.Shoes)
                      .HasForeignKey(s => s.GenreId);
            });

            // ShoeSize (composite PK)
            modelBuilder.Entity<ShoeSize>(entity =>
            {
                entity.HasKey(ss => new { ss.ShoeId, ss.ColorId, ss.SizeId });

                entity.HasOne(ss => ss.Shoe)
                      .WithMany(s => s.ShoeSizes)
                      .HasForeignKey(ss => ss.ShoeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ss => ss.Size)
                      .WithMany(s => s.ShoeSizes)
                      .HasForeignKey(ss => ss.SizeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
