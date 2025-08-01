using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BaiGiuaKy.Models;

public partial class StudentDb22bitv04Context : DbContext
{
    public StudentDb22bitv04Context()
    {
    }

    public StudentDb22bitv04Context(DbContextOptions<StudentDb22bitv04Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=StudentDB_22BITV04;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BED828A04FB");

            entity.ToTable("Department");

            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.DepartmentName).HasMaxLength(100);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52B99097E67A4");

            entity.ToTable("Student");

            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Hometown).HasMaxLength(100);
            entity.Property(e => e.PhotoPath).HasMaxLength(200);
            entity.Property(e => e.StudentSchoolYear).HasMaxLength(50);

            entity.HasOne(d => d.Department).WithMany(p => p.Students)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__Student__Departm__267ABA7A");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
