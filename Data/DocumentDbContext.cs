// Data/DocumentDbContext.cs
using Microsoft.EntityFrameworkCore;
using GisyWeb.Models;

namespace GisyWeb.Data
{
    public class DocumentDbContext : DbContext
    {
        public DocumentDbContext(DbContextOptions<DocumentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Document> Documents { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasIndex(e => e.Categorie);
                entity.HasIndex(e => e.EstPublie);
                entity.HasIndex(e => e.DateCreation);
                entity.HasIndex(e => e.EstPayant);
            });
        }
    }
}