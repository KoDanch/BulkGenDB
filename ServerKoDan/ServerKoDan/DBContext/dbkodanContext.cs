#nullable disable
using Microsoft.EntityFrameworkCore;

namespace ServerKoDan.Models;

public partial class dbkodanContext : DbContext
{
    public dbkodanContext(DbContextOptions<dbkodanContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MyAuto> MyAutos { get; set; }

    public virtual DbSet<MyProduct> MyProducts { get; set; }

    public virtual DbSet<MyUser> MyUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MyAuto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MyAuto__3214EC07D9C6E46B");

            entity.ToTable("MyAuto");

            entity.Property(e => e.Cityofman)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("cityofman");
            entity.Property(e => e.Engine)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("engine");
            entity.Property(e => e.Model)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("model");
            entity.Property(e => e.Stamp)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("stamp");
            entity.Property(e => e.Yearofman).HasColumnName("yearofman");
        });

        modelBuilder.Entity<MyProduct>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MyProduc__3214EC075C58A0F4");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<MyUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MyUser__3214EC079962C1A5");

            entity.ToTable("MyUser");

            entity.Property(e => e.City)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Surname)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("surname");
            entity.Property(e => e.Yearold).HasColumnName("yearold");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}