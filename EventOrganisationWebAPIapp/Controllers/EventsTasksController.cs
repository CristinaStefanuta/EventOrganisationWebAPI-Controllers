using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EventOrganisationWebAPIapp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventOrganisationWebAPIapp.Models;

namespace EventOrganisationWebAPIapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsTasksController : ControllerBase
    {
        private readonly EventTasksContext _context;

        public EventsTasksController(EventTasksContext context)
        {
            _context = context;
        }

        // GET: api/EventsTasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventTasks>>> GetEventTasks()
        {
            return await _context.EventTasks.ToListAsync();
        }

        // GET: api/EventsTasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventTasks>> GetEventTasks(int id)
        {
            var eventTasks = await _context.EventTasks.FindAsync(id);

            if (eventTasks == null)
            {
                return NotFound();
            }

            return eventTasks;
        }

        // PUT: api/EventsTasks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEventTasks(int id, EventTasks eventTasks)
        {
            if (id != eventTasks.ID)
            {
                return BadRequest();
            }

            _context.Entry(eventTasks).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventTasksExists(id))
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

        // POST: api/EventsTasks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EventTasks>> PostEventTasks(EventTasks eventTasks)
        {
            _context.EventTasks.Add(eventTasks);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEventTasks", new { id = eventTasks.ID }, eventTasks);
        }

        // DELETE: api/EventsTasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventTasks(int id)
        {
            var eventTasks = await _context.EventTasks.FindAsync(id);
            if (eventTasks == null)
            {
                return NotFound();
            }

            _context.EventTasks.Remove(eventTasks);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EventTasksExists(int id)
        {
            return _context.EventTasks.Any(e => e.ID == id);
        }
    }
}
