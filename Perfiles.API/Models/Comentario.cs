namespace CamiloAngel.API.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        // Relación con perfil
        public int PerfilId { get; set; }
        public Perfil? Perfil { get; set; }

        // Relación con Usuario que hizo el comentario
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public string? NombreUsuario { get; set; }
    }
}
