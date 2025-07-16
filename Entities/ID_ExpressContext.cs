using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace IDExpress_25May2025.Entities
{
    public partial class ID_ExpressContext : DbContext
    {
        public ID_ExpressContext()
        {
        }

        public ID_ExpressContext(DbContextOptions<ID_ExpressContext> options)
            : base(options)
        {
        }

        public virtual DbSet<CanNangTinhCuoc> CanNangTinhCuocs { get; set; } = null!;
        public virtual DbSet<DichVu> DichVus { get; set; } = null!;
        public virtual DbSet<GioiThieu> GioiThieus { get; set; } = null!;
        public virtual DbSet<HomePage> HomePages { get; set; } = null!;
        public virtual DbSet<ThongTinDanhGium> ThongTinDanhGia { get; set; } = null!;
        public virtual DbSet<ThongTinLienLac> ThongTinLienLacs { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ID_Express;Persist Security Info=True;User ID=sa;Password=123456;Trust Server Certificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CanNangTinhCuoc>(entity =>
            {
                entity.ToTable("CanNangTinhCuoc");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.HangVc)
                    .HasMaxLength(50)
                    .HasColumnName("HangVC");
            });

            modelBuilder.Entity<DichVu>(entity =>
            {
                entity.HasKey(e => e.MaDichVu)
                    .HasName("PK__DichVu__C0E6DE8F56F9C841");

                entity.ToTable("DichVu");

                entity.Property(e => e.MaDichVu)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TenDichVu).HasMaxLength(255);
            });

            modelBuilder.Entity<GioiThieu>(entity =>
            {
                entity.ToTable("GioiThieu");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.TieuDe).HasMaxLength(255);
            });

            modelBuilder.Entity<HomePage>(entity =>
            {
                entity.ToTable("HomePage");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.TieuDe).HasMaxLength(255);
            });

            modelBuilder.Entity<ThongTinDanhGium>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Avatar).HasMaxLength(50);

                entity.Property(e => e.ChucDanh).HasMaxLength(13);

                entity.Property(e => e.NoiDung).HasMaxLength(255);

                entity.Property(e => e.Ten).HasMaxLength(50);
            });

            modelBuilder.Entity<ThongTinLienLac>(entity =>
            {
                entity.ToTable("ThongTinLienLac");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.DiaChi).HasMaxLength(255);

                entity.Property(e => e.Gmail).HasMaxLength(50);

                entity.Property(e => e.Sdt)
                    .HasMaxLength(13)
                    .HasColumnName("SDT");

                entity.Property(e => e.Ten).HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
