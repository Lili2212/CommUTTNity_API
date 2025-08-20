// Controllers/NoticiasController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CommUTTNity_API.Data;
using CommUTTNity_API.Models;

namespace CommUTTNity_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoticesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NoticesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Noticias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notice>>> GetNoticias()
        {
            return await _context.Noticias
                .Include(n => n.Autor)
                .OrderByDescending(n => n.FechaPublicacion)
                .ToListAsync();
        }

        // GET: api/Noticias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Notice>> GetNoticia(int id)
        {
            var noticia = await _context.Noticias
                .Include(n => n.Autor)
                .Include(n => n.Compartidos)
                .FirstOrDefaultAsync(n => n.NoticiaID == id);

            if (noticia == null)
            {
                return NotFound();
            }

            return noticia;
        }

        // POST: api/Noticias
        [HttpPost]
        public async Task<ActionResult<Notice>> PostNoticia(Notice noticia)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            try
            {
                _context.Noticias.Add(noticia);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest(new { error = "DB_UPDATE_ERROR", detail = ex.Message, inner = ex.InnerException?.Message });
            }
            return CreatedAtAction("GetNoticia", new { id = noticia.NoticiaID }, noticia);
        }

        // PUT: api/Noticias/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNoticia(int id, Notice noticia)
        {
            if (id != noticia.NoticiaID)
            {
                return BadRequest();
            }

            _context.Entry(noticia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NoticiaExists(id))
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

        // DELETE: api/Noticias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNoticia(int id)
        {
            var noticia = await _context.Noticias.FindAsync(id);
            if (noticia == null)
            {
                return NotFound();
            }

            _context.Noticias.Remove(noticia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool NoticiaExists(int id)
        {
            return _context.Noticias.Any(e => e.NoticiaID == id);
        }
    }
}