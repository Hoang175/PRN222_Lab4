using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DAO.Models;

public partial class CourseDbContext : DbContext
{
    public CourseDbContext()
    {
    }

    public CourseDbContext(DbContextOptions<CourseDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<Instructor> Instructors { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Lab4_CourseDB;User Id=sa;Password=Hoang_175@abc;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Course__3214EC0760F8A73F");

            entity.ToTable("Course");

            entity.Property(e => e.HocPhi).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TenKhoaHoc).HasMaxLength(150);

            entity.HasOne(d => d.IdSubjectNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.IdSubject)
                .HasConstraintName("FK__Course__IdSubjec__3C69FB99");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.IdEnrollment).HasName("PK__Enrollme__5EBB800FF9FA9A07");

            entity.ToTable("Enrollment");

            entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK__Enrollmen__Cours__4222D4EF");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__Enrollmen__Stude__412EB0B6");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasKey(e => e.IdInstructor).HasName("PK__Instruct__108500447194A2D7");

            entity.ToTable("Instructor");

            entity.Property(e => e.ChuyenMon).HasMaxLength(100);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenGiangVien).HasMaxLength(100);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.IdSchedule).HasName("PK__Schedule__D16D3B6228CF30EC");

            entity.ToTable("Schedule");

            entity.HasOne(d => d.IdCourseNavigation).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.IdCourse)
                .HasConstraintName("FK__Schedule__IdCour__44FF419A");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.IdStudent).HasName("PK__Student__61B35104B06EDA1E");

            entity.ToTable("Student");

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenSinhVien).HasMaxLength(100);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.IdSubject).HasName("PK__Subject__BD949FF5C2069A6D");

            entity.ToTable("Subject");

            entity.Property(e => e.CapDo).HasMaxLength(50);
            entity.Property(e => e.TenMonHoc).HasMaxLength(100);

            entity.HasOne(d => d.IdInstructorNavigation).WithMany(p => p.Subjects)
                .HasForeignKey(d => d.IdInstructor)
                .HasConstraintName("FK__Subject__IdInstr__398D8EEE");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
