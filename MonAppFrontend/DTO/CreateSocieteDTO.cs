namespace MonAppFrontend.DTO
{
    public class CreateSocieteDTO
    {
        public string Nom { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? NumeroSiret { get; set; }
        public string? NumeroTva { get; set; }
        public string? LogoUrl { get; set; }
    }
}