using ASI.Basecode.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data
{
    public partial class AsiBasecodeDBContext : DbContext
    {
        public AsiBasecodeDBContext()
        {
        }

        public AsiBasecodeDBContext(DbContextOptions<AsiBasecodeDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Training> Trainings { get; set; }
        public virtual DbSet<Topic> Topics { get; set; }
        public virtual DbSet<Material> Materials { get; set; }
        public virtual DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(user =>
            {
                user.HasKey(u => u.UserId); // primary key

                user.HasIndex(u => u.UserId, "UQ__Users__1788CC4D5F4A160F")
                    .IsUnique(); // for SQL Indexing which makes searches faster

                user.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                user.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                user.Property(u => u.Password)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                user.Property(u => u.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                user.Property(u => u.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                user.Property(u => u.UserId)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Category>(category =>
            {
                category.HasKey(c => c.CategoryId); // primary key

                category.HasIndex(c => c.CategoryId, "UQ__Categories__982873SDAK9832")
                        .IsUnique();

                category.Property(c => c.CategoryId)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false);

                category.Property(c => c.Name)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false);

                category.Property(c => c.Description)
                        .IsRequired()
                        .HasMaxLength(150)
                        .IsUnicode(false);

                category.Property(u => u.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                category.Property(u => u.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

            });

            modelBuilder.Entity<Training>(training =>
            {
                training.HasKey(t => t.TrainingId); // primary key

                training.HasIndex(t => t.TrainingId, "UQ__Training__KJJDF89219088LK")
                        .IsUnique();

                training.Property(t => t.TrainingId)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false);

                training.Property(t => t.Title)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false);

                training.Property(t => t.Description)
                        .IsRequired()
                        .HasMaxLength(150)
                        .IsUnicode(false);

                training.Property(t => t.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                training.Property(t => t.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                training.HasOne(t => t.Author)
                        .WithMany(u => u.Trainings)
                        .HasForeignKey(t => t.AuthorId)
                        .OnDelete(DeleteBehavior.Restrict);

                training.HasOne(t => t.Category)
                        .WithMany(c => c.Trainings)
                        .HasForeignKey(t => t.CategoryId)
                        .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Topic>(topic =>
            {
                topic.HasKey(to => to.TopicId); // primary key

                topic.HasIndex(to => to.TopicId, "UQ__Topics__KJKASD1239809")
                        .IsUnique();

                topic.Property(to => to.TopicId)
                     .IsRequired()
                     .HasMaxLength(50)
                     .IsUnicode(false);

                topic.Property(to => to.Title)
                     .IsRequired()
                     .HasMaxLength(100)
                     .IsUnicode(false);

                topic.Property(to => to.Description)
                     .HasMaxLength(250)
                     .IsUnicode(false);

                topic.Property(to => to.OrderIndex)
                     .HasMaxLength(20)
                     .IsUnicode(false);

                topic.Property(to => to.TrainingId)
                     .IsRequired();

                topic.Property(to => to.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                topic.Property(to => to.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                topic.HasOne(to => to.Training)
                     .WithMany(t => t.Topics)
                     .HasForeignKey(t => t.TrainingId)
                     .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Material>(material =>
            {
                material.HasKey(m => m.MaterialId);

                material.Property(m => m.Name)
                        .IsRequired()
                        .HasMaxLength(100)
                        .IsUnicode(false);

                material.Property(m => m.Description)
                        .HasMaxLength(250)
                        .IsUnicode(false);

                material.Property(m => m.FileId)
                        .HasMaxLength(100)
                        .IsUnicode(false);

                material.Property(m => m.Type)
                        .HasMaxLength(50)
                        .IsUnicode(false);

                material.Property(m => m.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                material.Property(m => m.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                material.HasOne(m => m.Topic)
                        .WithMany(t => t.Materials)
                        .HasForeignKey(m => m.TopicId)
                        .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Rating>(rating =>
            {
                rating.HasKey(r => r.RatingId);

                rating.HasIndex(r => r.RatingId, "UQ__Ratings__ASKJBF98DFSAK43")
                        .IsUnique();

                rating.Property(t => t.RatingId)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(false);

                rating.Property(r => r.Ratings)
                        .IsRequired()   
                        .IsUnicode(false);

                rating.Property(r => r.Comment)
                        .HasMaxLength(200)
                        .IsUnicode(false);

                rating.Property(t => t.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                rating.Property(t => t.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");

                rating.HasOne(r => r.Training)
                      .WithMany(t => t.Ratings)
                      .HasForeignKey(r => r.TrainingId)
                      .OnDelete(DeleteBehavior.Cascade);

                rating.HasOne(r => r.User)
                      .WithMany(u => u.Ratings)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is Topic || e.Entity is Material)
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.Now;
                }
                entry.Property("UpdatedAt").CurrentValue = DateTime.Now;
            }

            return base.SaveChanges();
        }
    }
}
