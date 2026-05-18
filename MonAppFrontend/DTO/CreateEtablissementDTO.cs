namespace MonAppFrontend.DTO
{
    public class CreateEtablissementDTO
    {
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal TVA { get; set; }
        public string? Description { get; set; }
    }
}