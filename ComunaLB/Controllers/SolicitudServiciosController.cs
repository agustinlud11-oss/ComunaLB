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
    public class SolicitudServiciosController : ControllerBase
    {
        private readonly LaBravaDbContext _context;

        public SolicitudServiciosController(LaBravaDbContext context)
        {
            _context = context;
        }

        // GET: api/SolicitudServicios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SolicitudServicio>>> GetSolicitudesServicios()
        {
            return await _context.SolicitudesServicios.ToListAsync();
        }

        // GET: api/SolicitudServicios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SolicitudServicio>> GetSolicitudServicio(int id)
        {
            var solicitud = await _context.SolicitudesServicios.FindAsync(id);
            if (solicitud == null) return NotFound();
            return solicitud;
        }

        // PUT: api/SolicitudServicios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSolicitudServicio(int id, SolicitudServicio solicitud)
        {
            if (id != solicitud.SolicitudID) return BadRequest();
            _context.Entry(solicitud).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SolicitudServicioExists(id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        // POST: api/SolicitudServicios
        [HttpPost]
        public async Task<ActionResult<SolicitudServicio>> PostSolicitudServicio(SolicitudServicio solicitud)
        {
            _context.SolicitudesServicios.Add(solicitud);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSolicitudServicio), new { id = solicitud.SolicitudID }, solicitud);
        }

        // DELETE: api/SolicitudServicios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSolicitudServicio(int id)
        {
            var solicitud = await _context.SolicitudesServicios.FindAsync(id);
            if (solicitud == null) return NotFound();
            _context.SolicitudesServicios.Remove(solicitud);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool SolicitudServicioExists(int id) =>
            _context.SolicitudesServicios.Any(e => e.SolicitudID == id);
    }
}