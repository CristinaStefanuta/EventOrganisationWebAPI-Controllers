using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventOrganisationWebAPIapp.Data;
using EventOrganisationWebAPIapp.Models;

namespace EventOrganisationWebAPIapp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventVenuesController : ControllerBase
    {
        private readonly EventTasksContext _context;

        public EventVenuesController(EventTasksContext context)
        {
            _context = context;
        }

        // GET: api/EventVenues
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventVenue>>> GetEventVenues()
        {
            return await _context.EventVenues.ToListAsync();
        }

        // GET: api/EventVenues/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventVenue>> GetEventVenue(int id)
        {
            var eventVenue = await _context.EventVenues.FindAsync(id);

            if (eventVenue == null)
            {
                return NotFound();
            }

            return eventVenue;
        }

        // PUT: api/EventVenues/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEventVenue(int id, EventVenue eventVenue)
        {
            if (id != eventVenue.ID)
            {
                return BadRequest();
            }

            _context.Entry(eventVenue).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EventVenueExists(id))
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

        // POST: api/EventVenues
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<EventVenue>> PostEventVenue(EventVenue eventVenue)
        {
            _context.EventVenues.Add(eventVenue);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEventVenue", new { id = eventVenue.ID }, eventVenue);
        }

        // DELETE: api/EventVenues/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEventVenue(int id)
        {
            var eventVenue = await _context.EventVenues.FindAsync(id);
            if (eventVenue == null)
            {
                return NotFound();
            }

            _context.EventVenues.Remove(eventVenue);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EventVenueExists(int id)
        {
            return _context.EventVenues.Any(e => e.ID == id);
        }
    }
}
