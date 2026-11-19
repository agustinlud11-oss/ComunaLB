using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComunaLB.Context;
using LaBravaService.Models;

namespace ComunaLB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResolucionsController : ControllerBase
    {
        private readonly LaBravaDbContext _context;

        public ResolucionsController(LaBravaDbContext context)
        {
            _context = context;
        }

        // GET: api/Resolucions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Resolucion>>> GetResoluciones()
        {
            return await _context.Resoluciones.ToListAsync();
        }

        // GET: api/Resolucions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Resolucion>> GetResolucion(int id)
        {
            var resolucion = await _context.Resoluciones.FindAsync(id);

            if (resolucion == null)
            {
                return NotFound();
            }

            return resolucion;
        }

        // PUT: api/Resolucions/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResolucion(int id, Resolucion resolucion)
        {
            if (id != resolucion.ResolucionID)
            {
                return BadRequest();
            }

            _context.Entry(resolucion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResolucionExists(id))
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

        // POST: api/Resolucions
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Resolucion>> PostResolucion(Resolucion resolucion)
        {
            _context.Resoluciones.Add(resolucion);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetResolucion", new { id = resolucion.ResolucionID }, resolucion);
        }

        // DELETE: api/Resolucions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResolucion(int id)
        {
            var resolucion = await _context.Resoluciones.FindAsync(id);
            if (resolucion == null)
            {
                return NotFound();
            }

            _context.Resoluciones.Remove(resolucion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ResolucionExists(int id)
        {
            return _context.Resoluciones.Any(e => e.ResolucionID == id);
        }
    }
}
