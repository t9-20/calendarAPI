using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalendarAPIApp.Models
{
    [Route("api/[controller]")]
    [ApiController]
    public class CanViewController : ControllerBase
    {
        private readonly AlarmContext _context;

        public CanViewController(AlarmContext context)
        {
            _context = context;
        }

        // GET: api/CanView
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CanView>>> GetCanView()
        {
            return await _context.CanView.ToListAsync();
        }

        // GET: api/CanView/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CanView>> GetCanView(int id)
        {
            var canView = await _context.CanView.FindAsync(id);

            if (canView == null)
            {
                return NotFound();
            }

            return canView;
        }

        // PUT: api/CanView/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCanView(int id, CanView canView)
        {
            if (id != canView.Id)
            {
                return BadRequest();
            }

            _context.Entry(canView).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CanViewExists(id))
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

        // POST: api/CanView
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CanView>> PostCanView(CanView canView)
        {
            _context.CanView.Add(canView);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCanView", new { id = canView.Id }, canView);
        }

        // DELETE: api/CanView/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCanView(int id)
        {
            var canView = await _context.CanView.FindAsync(id);
            if (canView == null)
            {
                return NotFound();
            }

            _context.CanView.Remove(canView);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CanViewExists(int id)
        {
            return _context.CanView.Any(e => e.Id == id);
        }
    }
}
