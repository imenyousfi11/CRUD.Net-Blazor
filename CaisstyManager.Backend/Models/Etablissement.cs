using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaisstyManager.Backend.Models
{
    [Table("Etablissements")]
    public class Etablissement
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est obligatoire")]
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone]
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La TVA est obligatoire")]
        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal TVA { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(200)]
        [Url]
        public string? SiteWeb { get; set; }

        [StringLength(50)]
        public string? NumeroFiscal { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public DateTime DateModification { get; set; } = DateTime.UtcNow;
    }
}