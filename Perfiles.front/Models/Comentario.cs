namespace CamiloAngel.front.Models
{
    public class Comentario
    {
        public int Id { get; set; }
        public string Texto { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public int PerfilId { get; set; }
        public int? UsuarioId { get; set; }
        public string? NombreUsuario { get; set; }
    }
}
