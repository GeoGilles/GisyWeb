// Models/Document.cs
using System.ComponentModel.DataAnnotations;

namespace GisyWeb.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Titre { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Auteur { get; set; }

        public string ContenuHTML { get; set; } = string.Empty;
        public string? ContenuTexte { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;
        public DateTime DateModification { get; set; } = DateTime.UtcNow;

        public bool EstPayant { get; set; } = false;

        [StringLength(50)]
        public string? Categorie { get; set; }

        [StringLength(200)]
        public string? MotsCles { get; set; }

        [StringLength(255)]
        public string? NomFichierOriginal { get; set; }

        public long TailleFichier { get; set; }
        public int NombreVues { get; set; } = 0;
        public bool EstPublie { get; set; } = false;
    }
}