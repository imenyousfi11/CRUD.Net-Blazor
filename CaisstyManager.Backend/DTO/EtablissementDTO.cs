using System;

namespace CaisstyManager.Backend.DTO
{
    public class EtablissementDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal TVA { get; set; }
        public string? LogoUrl { get; set; }
        public string? Description { get; set; }
        public string? SiteWeb { get; set; }
        public string? NumeroFiscal { get; set; }
        public DateTime DateCreation { get; set; }
        public bool IsActive { get; set; }
    }
}