using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComunaLB.Context;
using LaBravaService.Models;

namespace ComunaLB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoUsuariosController : ControllerBase
    {
        private readonly LaBravaDbContext _context;

        public TipoUsuariosController(LaBravaDbContext context)
        {
            _context = context;
        }

        // GET: api/TipoUsuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TipoUsuario>>> GetTiposUsuario()
        {
            return await _context.TiposUsuario.ToListAsync();
        }

        // GET: api/TipoUsuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TipoUsuario>> GetTipoUsuario(int id)
        {
            var tipo = await _context.TiposUsuario.FindAsync(id);
            if (tipo == null) return NotFound();
            return tipo;
        }

        // PUT: api/TipoUsuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTipoUsuario(int id, TipoUsuario tipoUsuario)
        {
            if (id != tipoUsuario.TipoUsuarioID) return BadRequest();
            _context.Entry(tipoUsuario).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoUsuarioExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // POST: api/TipoUsuarios
        [HttpPost]
        public async Task<ActionResult<TipoUsuario>> PostTipoUsuario(TipoUsuario tipoUsuario)
        {
            _context.TiposUsuario.Add(tipoUsuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTipoUsuario), new { id = tipoUsuario.TipoUsuarioID }, tipoUsuario);
        }

        // DELETE: api/TipoUsuarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTipoUsuario(int id)
        {
            var tipo = await _context.TiposUsuario.FindAsync(id);
            if (tipo == null) return NotFound();
            _context.TiposUsuario.Remove(tipo);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool TipoUsuarioExists(int id) =>
            _context.TiposUsuario.Any(e => e.TipoUsuarioID == id);
    }
}