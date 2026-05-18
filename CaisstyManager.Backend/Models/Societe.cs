using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CaisstyManager.Backend.Models
{
    [Table("Societes")]
    public class Societe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string? NumeroSiret { get; set; }

        [StringLength(50)]
        public string? NumeroTva { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}