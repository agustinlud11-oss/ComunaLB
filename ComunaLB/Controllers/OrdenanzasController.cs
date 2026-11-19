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
    public class OrdenanzasController : ControllerBase
    {
        private readonly LaBravaDbContext _context;

        public OrdenanzasController(LaBravaDbContext context)
        {
            _context = context;
        }

        // GET: api/Ordenanzas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ordenanza>>> GetOrdenanzas()
        {
            return await _context.Ordenanzas.ToListAsync();
        }

        // GET: api/Ordenanzas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ordenanza>> GetOrdenanza(int id)
        {
            var ordenanza = await _context.Ordenanzas.FindAsync(id);

            if (ordenanza == null)
            {
                return NotFound();
            }

            return ordenanza;
        }

        // PUT: api/Ordenanzas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrdenanza(int id, Ordenanza ordenanza)
        {
            if (id != ordenanza.OrdenanzaID)
            {
                return BadRequest();
            }

            _context.Entry(ordenanza).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrdenanzaExists(id))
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

        // POST: api/Ordenanzas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ordenanza>> PostOrdenanza(Ordenanza ordenanza)
        {
            _context.Ordenanzas.Add(ordenanza);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrdenanza", new { id = ordenanza.OrdenanzaID }, ordenanza);
        }

        // DELETE: api/Ordenanzas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrdenanza(int id)
        {
            var ordenanza = await _context.Ordenanzas.FindAsync(id);
            if (ordenanza == null)
            {
                return NotFound();
            }

            _context.Ordenanzas.Remove(ordenanza);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrdenanzaExists(int id)
        {
            return _context.Ordenanzas.Any(e => e.OrdenanzaID == id);
        }
    }
}
