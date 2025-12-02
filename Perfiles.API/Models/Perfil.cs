namespace CamiloAngel.API.Models
{
    public class Perfil
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string? ImagenUrl { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        
        // Relación con usuario creador
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        
        // Relación con comentarios
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}
