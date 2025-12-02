using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CamiloAngel.API.Data;
using CamiloAngel.API.Models;

namespace CamiloAngel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComentariosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ComentariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Comentarios/perfil/5
        [HttpGet("perfil/{perfilId}")]
        public async Task<ActionResult<IEnumerable<Comentario>>> GetComentariosByPerfil(int perfilId)
        {
            return await _context.Comentarios
                .Include(c => c.Usuario)
                .Where(c => c.PerfilId == perfilId)
                .OrderByDescending(c => c.FechaCreacion)
                .Select(c => new Comentario
                {
                    Id = c.Id,
                    Texto = c.Texto,
                    FechaCreacion = c.FechaCreacion,
                    PerfilId = c.PerfilId,
                    UsuarioId = c.UsuarioId,
                    NombreUsuario = c.Usuario != null ? c.Usuario.NombreUsuario : "Usuario Anónimo"
                })
                .ToListAsync();
        }

        // POST: api/Comentarios
        [HttpPost]
        public async Task<ActionResult<Comentario>> PostComentario(Comentario comentario)
        {
            comentario.FechaCreacion = DateTime.Now;
            
            // Obtener nombre de usuario si existe
            if (comentario.UsuarioId.HasValue)
            {
                var usuario = await _context.Usuarios.FindAsync(comentario.UsuarioId.Value);
                if (usuario != null)
                {
                    comentario.NombreUsuario = usuario.NombreUsuario;
                }
            }
            
            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetComentariosByPerfil), new { perfilId = comentario.PerfilId }, comentario);
        }

        // DELETE: api/Comentarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComentario(int id)
        {
            var comentario = await _context.Comentarios.FindAsync(id);
            if (comentario == null)
            {
                return NotFound();
            }

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
