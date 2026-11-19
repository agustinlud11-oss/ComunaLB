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
    public class ReclamoesController : ControllerBase
    {
        private readonly LaBravaDbContext _context;

        public ReclamoesController(LaBravaDbContext context)
        {
            _context = context;
        }

        // GET: api/Reclamoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reclamo>>> GetReclamos()
        {
            return await _context.Reclamos.ToListAsync();
        }

        // GET: api/Reclamoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Reclamo>> GetReclamo(int id)
        {
            var reclamo = await _context.Reclamos.FindAsync(id);

            if (reclamo == null)
            {
                return NotFound();
            }

            return reclamo;
        }

        // PUT: api/Reclamoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReclamo(int id, Reclamo reclamo)
        {
            if (id != reclamo.ReclamoID)
            {
                return BadRequest();
            }

            _context.Entry(reclamo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReclamoExists(id))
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

        // POST: api/Reclamoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Reclamo>> PostReclamo(Reclamo reclamo)
        {
            _context.Reclamos.Add(reclamo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReclamo", new { id = reclamo.ReclamoID }, reclamo);
        }

        // DELETE: api/Reclamoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReclamo(int id)
        {
            var reclamo = await _context.Reclamos.FindAsync(id);
            if (reclamo == null)
            {
                return NotFound();
            }

            _context.Reclamos.Remove(reclamo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReclamoExists(int id)
        {
            return _context.Reclamos.Any(e => e.ReclamoID == id);
        }
    }
}
