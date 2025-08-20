using CommUTTNity_API.Controllers;
using CommUTTNity_API.Data;
using CommUTTNity_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CommUTTNity_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicacionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PublicacionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Publicaciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<publicacion>>> GetPublicaciones()
        {
            return await _context.Publicaciones
                .Include(p => p.Usuario)
                .OrderByDescending(p => p.FechaPublicacion)
                .ToListAsync();
        }

        // GET: api/Publicaciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<publicacion>> GetPublicacion(int id)
        {
            var publicacion = await _context.Publicaciones
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.PublicacionID == id);

            if (publicacion == null)
            {
                return NotFound();
            }

            return publicacion;
        }

        // GET: api/Publicaciones/Usuario/5
        [HttpGet("Usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<publicacion>>> GetPublicacionesByUsuario(int usuarioId)
        {
            return await _context.Publicaciones
                .Include(p => p.Usuario)
                .Where(p => p.UsuarioID == usuarioId)
                .OrderByDescending(p => p.FechaPublicacion)
                .ToListAsync();
        }

        // POST: api/Publicaciones
        [HttpPost]
        public async Task<ActionResult<publicacion>> PostPublicacion(publicacion publicacion)
        {
            // Verifica lo que está recibiendo el servidor
            Console.WriteLine(JsonConvert.SerializeObject(publicacion));

            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(publicacion.Titulo) || string.IsNullOrWhiteSpace(publicacion.Contenido))
            {
                return BadRequest("Faltan campos obligatorios: Titulo o Contenido.");
            }

            // Agregar la publicación al contexto y guardar
            _context.Publicaciones.Add(publicacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPublicacion", new { id = publicacion.PublicacionID }, publicacion);
        }

        // PUT: api/Publicaciones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPublicacion(int id, publicacion publicacion)
        {
            if (id != publicacion.PublicacionID)
            {
                return BadRequest();
            }

            _context.Entry(publicacion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PublicacionExists(id))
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

        // DELETE: api/Publicaciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublicacion(int id)
        {
            var publicacion = await _context.Publicaciones.FindAsync(id);
            if (publicacion == null)
            {
                return NotFound();
            }

            _context.Publicaciones.Remove(publicacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PublicacionExists(int id)
        {
            return _context.Publicaciones.Any(e => e.PublicacionID == id);
        }
    }
}
