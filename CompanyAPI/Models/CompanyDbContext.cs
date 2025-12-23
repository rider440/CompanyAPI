using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CompanyAPI.Models;

public partial class CompanyDbContext : DbContext
{
    public CompanyDbContext()
    {
    }

    public CompanyDbContext(DbContextOptions<CompanyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CompanyMaster> CompanyMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Configure your database provider here, e.g.:
            // optionsBuilder.UseSqlServer("YourConnectionString");
        }
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompanyMaster>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__COMPANY___73B8DCFF8487E767");

            entity.ToTable("COMPANY_MASTER");

            entity.HasIndex(e => e.CompanyName, "UQ__COMPANY___14099D26EC227330").IsUnique();

            entity.HasIndex(e => e.CompanyEmail, "UQ__COMPANY___6B9735732DF2630C").IsUnique();

            entity.Property(e => e.CompanyId).HasColumnName("COMPANY_ID");
            entity.Property(e => e.CompanyAddress)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("COMPANY_ADDRESS");
            entity.Property(e => e.CompanyCountry)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPANY_COUNTRY");
            entity.Property(e => e.CompanyEmail)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("COMPANY_EMAIL");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("COMPANY_NAME");
            entity.Property(e => e.CompanyOwnerName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPANY_OWNER_NAME");
            entity.Property(e => e.CompanyPhone)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("COMPANY_PHONE");
            entity.Property(e => e.CompanyStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("COMPANY_STATUS");
            entity.Property(e => e.CompanyType)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPANY_TYPE");
            entity.Property(e => e.CompanyWebsite)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("COMPANY_WEBSITE");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("CREATED_AT");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("GST_NO");
            entity.Property(e => e.PanNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAN_NO");
            entity.Property(e => e.TanNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TAN_NO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
