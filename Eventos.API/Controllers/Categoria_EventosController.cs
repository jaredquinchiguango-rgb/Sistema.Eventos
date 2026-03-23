using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Eventos.API.Data;
using Eventos.Modelos;

namespace Eventos.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Categoria_EventosController : ControllerBase
    {
        private readonly EventosAPIContext _context;

        public Categoria_EventosController(EventosAPIContext context)
        {
            _context = context;
        }

        // GET: api/Categoria_Eventos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria_Evento>>> GetCategoria_Evento()
        {
            return await _context.Categoria_Evento.ToListAsync();
        }

        // GET: api/Categoria_Eventos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria_Evento>> GetCategoria_Evento(int id)
        {
            var categoria_Evento = await _context.Categoria_Evento.FindAsync(id);

            if (categoria_Evento == null)
            {
                return NotFound();
            }

            return categoria_Evento;
        }

        // PUT: api/Categoria_Eventos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoria_Evento(int id, Categoria_Evento categoria_Evento)
        {
            if (id != categoria_Evento.cat_eve_id)
            {
                return BadRequest();
            }

            _context.Entry(categoria_Evento).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Categoria_EventoExists(id))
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

        // POST: api/Categoria_Eventos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Categoria_Evento>> PostCategoria_Evento(Categoria_Evento categoria_Evento)
        {
            _context.Categoria_Evento.Add(categoria_Evento);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCategoria_Evento", new { id = categoria_Evento.cat_eve_id }, categoria_Evento);
        }

        // DELETE: api/Categoria_Eventos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoria_Evento(int id)
        {
            var categoria_Evento = await _context.Categoria_Evento.FindAsync(id);
            if (categoria_Evento == null)
            {
                return NotFound();
            }

            _context.Categoria_Evento.Remove(categoria_Evento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Categoria_EventoExists(int id)
        {
            return _context.Categoria_Evento.Any(e => e.cat_eve_id == id);
        }
    }
}
