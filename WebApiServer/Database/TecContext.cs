using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApiServer.Database;

public partial class TecContext : DbContext
{
    public TecContext()
    {
    }

    public TecContext(DbContextOptions<TecContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<MainCourse> MainCourses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<VwCourse> VwCourses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Course__3214EC07A9E3A2FB");

            entity.ToTable("Course");

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.MainCourse).WithMany(p => p.Courses)
                .HasForeignKey(d => d.MainCourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course__MainCour__5070F446");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Courses)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course__TeacherI__5165187F");

            entity.HasMany(d => d.Students).WithMany(p => p.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CourseStudent",
                    r => r.HasOne<Student>().WithMany()
                        .HasForeignKey("StudentId")
                        .HasConstraintName("FK__CourseStu__Stude__5535A963"),
                    l => l.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__CourseStu__Cours__5441852A"),
                    j =>
                    {
                        j.HasKey("CourseId", "StudentId").HasName("PK__CourseSt__4A01231EADFDB3CF");
                        j.ToTable("CourseStudent");
                        j.HasIndex(new[] { "CourseId" }, "IX_CourseStudent_CourseId");
                    });
        });

        modelBuilder.Entity<MainCourse>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MainCour__3214EC075D37F324");

            entity.ToTable("MainCourse");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Student__3214EC078817A334");

            entity.ToTable("Student");

            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Teacher__3214EC070201FB2E");

            entity.ToTable("Teacher");

            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<VwCourse>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Course");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
