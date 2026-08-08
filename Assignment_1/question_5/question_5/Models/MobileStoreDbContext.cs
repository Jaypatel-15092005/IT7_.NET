using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace question_5.Models;

public partial class MobileStoreDbContext : DbContext
{
    public MobileStoreDbContext()
    {
    }

    public MobileStoreDbContext(DbContextOptions<MobileStoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<MobileInfo> MobileInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-TUGBC9O\\SQLEXPRESS04;Initial Catalog=MobileStoreDB;Integrated Security=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("Manufacturer");

            entity.Property(e => e.ManufacturerId).ValueGeneratedNever();
            entity.Property(e => e.ManufacturerName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MobileInfo>(entity =>
        {
            entity.HasKey(e => e.MobileId).HasName("PK__MobileIn__D6D732D4096DC120");

            entity.ToTable("MobileInfo");

            entity.Property(e => e.MobileName).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Ram).HasColumnName("RAM");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.MobileInfos)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MobileInfo_Manufacturer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
