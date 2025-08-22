namespace Proyecto_Api.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string? NombreUsuario { get; set; }
        public string? Contraseña { get; set; }
        public string? NombreCompleto { get; set; }
        public string? LocalAsignado { get; set; }
        public int RolId { get; set; }

        public Rol? Rol { get; set; }
    }
}
