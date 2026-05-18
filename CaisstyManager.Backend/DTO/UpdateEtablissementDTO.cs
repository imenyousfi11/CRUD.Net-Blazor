using System.ComponentModel.DataAnnotations;

namespace CaisstyManager.Backend.DTO
{
    public class UpdateEtablissementDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est obligatoire")]
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La TVA est obligatoire")]
        [Range(0, 100)]
        public decimal TVA { get; set; }

        public string? LogoUrl { get; set; }
        public string? Description { get; set; }
        public string? SiteWeb { get; set; }
        public string? NumeroFiscal { get; set; }
        public bool IsActive { get; set; }
    }
}