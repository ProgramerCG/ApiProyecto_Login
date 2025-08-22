namespace Proyecto_Api.Models
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string NombreCompleto { get; set; }
        public string Rol { get; set; }
        public string? LocalAsignado { get; set; }
    }
}
