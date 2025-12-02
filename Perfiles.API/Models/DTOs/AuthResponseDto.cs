namespace CamiloAngel.API.Models.DTOs
{
    public class AuthResponseDto
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
