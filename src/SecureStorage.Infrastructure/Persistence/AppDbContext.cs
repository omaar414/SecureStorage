using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SecureStorage.Application.Entities;


namespace SecureStorage.Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> oprions) : base(oprions) { }
        public DbSet<StoredObject> StoredObjects => Set<StoredObject>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StoredObject>(entity =>
            {
                entity.ToTable("stored_objects");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(512);
                entity.Property(e => e.Location).IsRequired().HasMaxLength(1024);
                entity.HasIndex(e => e.Location).IsUnique();
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Length).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
    }
}