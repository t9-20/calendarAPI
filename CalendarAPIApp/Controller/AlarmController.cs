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
    public class AlarmController : ControllerBase
    {
        private readonly AlarmContext _context;

        public AlarmController(AlarmContext context)
        {
            _context = context;
        }

        // GET: api/Alarm
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alarm>>> GetAlarm()
        {
            return await _context.Alarm.ToListAsync();
        }

        // GET: api/Alarm/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Alarm>> GetAlarm(int id)
        {
            var alarm = await _context.Alarm.FindAsync(id);

            if (alarm == null)
            {
                return NotFound();
            }

            return alarm;
        }

        // PUT: api/Alarm/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlarm(int id, Alarm alarm)
        {
            if (id != alarm.Id)
            {
                return BadRequest();
            }

            _context.Entry(alarm).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlarmExists(id))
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

        // POST: api/Alarm
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Alarm>> PostAlarm(Alarm alarm)
        {
            _context.Alarm.Add(alarm);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAlarm", new { id = alarm.Id }, alarm);
        }

        // DELETE: api/Alarm/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlarm(int id)
        {
            var alarm = await _context.Alarm.FindAsync(id);
            if (alarm == null)
            {
                return NotFound();
            }

            _context.Alarm.Remove(alarm);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AlarmExists(int id)
        {
            return _context.Alarm.Any(e => e.Id == id);
        }
    }
}
