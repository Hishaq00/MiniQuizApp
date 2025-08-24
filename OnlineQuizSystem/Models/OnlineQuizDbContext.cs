using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OnlineQuizSystem.Models;

public partial class OnlineQuizDbContext : DbContext
{
    public OnlineQuizDbContext()
    {
    }

    public OnlineQuizDbContext(DbContextOptions<OnlineQuizDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Exams__3214EC07A3BCEA3C");

            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Question__3214EC07B0D6CB54");

            entity.Property(e => e.CorrectAnswer).HasMaxLength(10);
            entity.Property(e => e.OptionA).HasMaxLength(100);
            entity.Property(e => e.OptionB).HasMaxLength(100);
            entity.Property(e => e.OptionC).HasMaxLength(100);
            entity.Property(e => e.OptionD).HasMaxLength(100);
            entity.Property(e => e.Text).HasMaxLength(500);

            entity.HasOne(d => d.Exam).WithMany(p => p.Questions)
                .HasForeignKey(d => d.ExamId)
                .HasConstraintName("FK__Questions__ExamI__3C69FB99");
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Results__3214EC07663DAA54");

            entity.Property(e => e.DateTaken)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Exam).WithMany(p => p.Results)
                .HasForeignKey(d => d.ExamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Results_Exams");

            entity.HasOne(d => d.User).WithMany(p => p.Results)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Results_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07D2D4C3CD");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534C6E7B0F8").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
