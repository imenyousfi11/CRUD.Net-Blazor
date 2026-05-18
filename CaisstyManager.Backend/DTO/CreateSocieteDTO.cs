using System.ComponentModel.DataAnnotations;

namespace CaisstyManager.Backend.DTO
{
    public class CreateSocieteDTO
    {
        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Adresse { get; set; } = string.Empty;

        [Required]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? NumeroSiret { get; set; }
        public string? NumeroTva { get; set; }
        public string? LogoUrl { get; set; }
    }
}