// Infrastructure/Services/DocumentStorageService.cs
using Microsoft.EntityFrameworkCore;
using GisyWeb.Data;
using GisyWeb.Models;

namespace GisyWeb.Infrastructure.Services
{
    public class DocumentStorageService
    {
        private readonly IDbContextFactory<DocumentDbContext> _contextFactory;

        public DocumentStorageService(IDbContextFactory<DocumentDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<Document>> ObtenirTousDocumentsAsync()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Documents
                .Where(d => d.EstPublie)
                .OrderByDescending(d => d.DateCreation)
                .ToListAsync();
        }

        public async Task<Document?> ObtenirDocumentParIdAsync(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var document = await context.Documents.FindAsync(id);

            if (document != null)
            {
                document.NombreVues++;
                await context.SaveChangesAsync();
            }

            return document;
        }

        public async Task<Document> SauvegarderDocumentAsync(Document document)
        {
            using var context = _contextFactory.CreateDbContext();

            document.DateCreation = DateTime.UtcNow;
            document.DateModification = DateTime.UtcNow;

            context.Documents.Add(document);
            await context.SaveChangesAsync();

            return document;
        }
    }
}