using System;
using System.Collections.Generic;
using Labb_3_Anropa_Databas.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb_3_Anropa_Databas.Data;

public partial class SchoolDBContext : DbContext
{
    /// <summary>
    /// Empty constructor used when the DbContext is created without options.
    /// </summary>
    public SchoolDBContext()
    {
    }

    /// <summary>
    /// Creates a DbContext with the specified options.
    /// </summary>
    public SchoolDBContext(DbContextOptions<SchoolDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseStatus> CourseStatuses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<GradeValue> GradeValues { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentsCourse> StudentsCourses { get; set; }

    /// <summary>
    /// Configures the connection to the SQL Server database.
    /// </summary>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Database = SchoolDB; Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

    /// <summary>
    /// Maps the models to the database's tables, keys and relationships.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Classes__3214EC279DE96CE0");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.Staff).WithMany(p => p.Classes)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Classes_Staff");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Courses__3214EC27CCBFC7C8");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<CourseStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__CourseSt__3214EC279E835EBC");

            entity.ToTable("CourseStatus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Status).HasMaxLength(10);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC27DFFECFDB");

            entity.ToTable("Department");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Grades__3214EC271E7ADBFD");

            entity.HasIndex(e => e.StudentsCoursesId, "UQ__Grades__549A762D45D5507F").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GradeValueId).HasColumnName("GradeValueID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.StudentsCoursesId).HasColumnName("StudentsCoursesID");

            entity.HasOne(d => d.GradeValue).WithMany(p => p.Grades)
                .HasForeignKey(d => d.GradeValueId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grades_GradeValues");

            entity.HasOne(d => d.Staff).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grades_Staff");

            entity.HasOne(d => d.StudentsCourses).WithOne(p => p.Grade)
                .HasForeignKey<Grade>(d => d.StudentsCoursesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grades_StudentsCourses");
        });

        modelBuilder.Entity<GradeValue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GradeVal__3214EC27AD57940B");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Grade).HasMaxLength(3);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Position__3214EC279DD90899");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DepartmentId).HasColumnName("DepartmentID");
            entity.Property(e => e.Position1)
                .HasMaxLength(100)
                .HasColumnName("Position");

            entity.HasOne(d => d.Department).WithMany(p => p.Positions)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Positions_Department");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Staff__3214EC27B96A8E7F");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PositionsId).HasColumnName("PositionsID");

            entity.HasOne(d => d.Positions).WithMany(p => p.Staff)
                .HasForeignKey(d => d.PositionsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Staff_Positions");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC27FB9B22EA");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClassId).HasColumnName("ClassID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.IdentityNr)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("IdentityNR");
            entity.Property(e => e.LastName).HasMaxLength(50);

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .HasConstraintName("FK_Students_Classes");
        });

        modelBuilder.Entity<StudentsCourse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Students__3214EC2734B0A495");

            entity.HasIndex(e => new { e.StudentsId, e.CoursesId }, "UQ_StudentsCourses").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CourseStatusId).HasColumnName("CourseStatusID");
            entity.Property(e => e.CoursesId).HasColumnName("CoursesID");
            entity.Property(e => e.StudentsId).HasColumnName("StudentsID");

            entity.HasOne(d => d.CourseStatus).WithMany(p => p.StudentsCourses)
                .HasForeignKey(d => d.CourseStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentsCourses_CourseStatus");

            entity.HasOne(d => d.Courses).WithMany(p => p.StudentsCourses)
                .HasForeignKey(d => d.CoursesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentsCourses_Courses");

            entity.HasOne(d => d.Students).WithMany(p => p.StudentsCourses)
                .HasForeignKey(d => d.StudentsId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StudentsCourses_Students");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    /// <summary>
    /// Hook for additional model configuration in another partial file.
    /// </summary>
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
