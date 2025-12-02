using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CamiloAngel.API.Data;
using CamiloAngel.API.Models;

namespace CamiloAngel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CamiloAngelController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CamiloAngelController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/CamiloAngel
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Perfil>>> GetPerfiles()
        {
            return await _context.Perfiles
                .Include(p => p.Comentarios)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        // GET: api/CamiloAngel/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Perfil>> GetPerfil(int id)
        {
            var perfil = await _context.Perfiles
                .Include(p => p.Comentarios)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (perfil == null)
            {
                return NotFound();
            }

            return perfil;
        }

        // POST: api/CamiloAngel
        [HttpPost]
        public async Task<ActionResult<Perfil>> PostPerfil([FromForm] string nombre, [FromForm] string telefono, [FromForm] string direccion, [FromForm] IFormFile? imagen, [FromForm] int? usuarioId)
        {
            var perfil = new Perfil
            {
                Nombre = nombre,
                Telefono = telefono,
                Direccion = direccion,
                FechaCreacion = DateTime.Now,
                UsuarioId = usuarioId
            };

            // Guardar imagen si se proporciona
            if (imagen != null && imagen.Length > 0)
            {
                var imagePath = await SaveImageAsync(imagen);
                perfil.ImagenUrl = imagePath;
            }

            _context.Perfiles.Add(perfil);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPerfil), new { id = perfil.Id }, perfil);
        }

        // PUT: api/CamiloAngel/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPerfil(int id, [FromForm] string nombre, [FromForm] string telefono, [FromForm] string direccion, [FromForm] IFormFile? imagen)
        {
            var perfil = await _context.Perfiles.FindAsync(id);
            if (perfil == null)
            {
                return NotFound();
            }

            perfil.Nombre = nombre;
            perfil.Telefono = telefono;
            perfil.Direccion = direccion;

            // Actualizar imagen si se proporciona una nueva
            if (imagen != null && imagen.Length > 0)
            {
                // Eliminar imagen anterior si existe
                if (!string.IsNullOrEmpty(perfil.ImagenUrl))
                {
                    DeleteImage(perfil.ImagenUrl);
                }

                var imagePath = await SaveImageAsync(imagen);
                perfil.ImagenUrl = imagePath;
            }

            _context.Entry(perfil).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PerfilExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/CamiloAngel/5?usuarioId=1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerfil(int id, [FromQuery] int? usuarioId)
        {
            var perfil = await _context.Perfiles.FindAsync(id);
            if (perfil == null)
            {
                return NotFound();
            }

            // Verificar que el usuario sea el creador del perfil
            if (perfil.UsuarioId != usuarioId)
            {
                return Forbid(); // 403 Forbidden
            }

            // Eliminar imagen si existe
            if (!string.IsNullOrEmpty(perfil.ImagenUrl))
            {
                DeleteImage(perfil.ImagenUrl);
            }

            _context.Perfiles.Remove(perfil);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PerfilExists(int id)
        {
            return _context.Perfiles.Any(e => e.Id == id);
        }

        private async Task<string> SaveImageAsync(IFormFile imagen)
        {
            // Crear carpeta wwwroot/image si no existe
            var imageFolder = Path.Combine(_environment.WebRootPath, "image");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }

            // Generar nombre único para la imagen
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imagen.FileName)}";
            var filePath = Path.Combine(imageFolder, fileName);

            // Guardar archivo
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }

            // Retornar ruta relativa
            return $"/image/{fileName}";
        }

        private void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            var fileName = Path.GetFileName(imagePath);
            var filePath = Path.Combine(_environment.WebRootPath, "image", fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
