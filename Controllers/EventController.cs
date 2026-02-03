using GestionEvents.Models;
using GestionEvents.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly AppDbContext _authContext;

        public EventController(AppDbContext authContext)
        {
            _authContext = authContext;
        }

        [HttpPost("AddEvent")]
        public async Task<IActionResult> AjoutEvent([FromBody] Evenements eventObj)
        {

            if (eventObj == null)
                return BadRequest("Event object is null");

            if (eventObj.Lieux == null || eventObj.Lieux.Any())
                return BadRequest("Event location (Lieux) not provided");

            var validLieux = new List<Lieu>();

            foreach (var lieu in eventObj.Lieux)
            {
                if (lieu.Idlieu <= 0)
                    return BadRequest("Invalid Idlieu value");

                var existingLieu = await _authContext.Lieux.FindAsync(lieu.Idlieu);
                if (existingLieu == null)
                    return NotFound($"Location with Idlieu {lieu.Idlieu} not found");

                validLieux.Add(existingLieu);
            }

            eventObj.Lieux = validLieux;

            _authContext.Events.Add(eventObj);
            await _authContext.SaveChangesAsync();

            return Ok(new { Msg = "Event added successfully!" });
        }

        [HttpGet("all")]
        public async Task<IActionResult> AllEvents()
        {
            var events = await _authContext.Events
                .Select(e => new
                {
                    e.IdEvent,
                    e.Nomevnt,
                    e.typeSport,
                    e.DateEvent,
                    e.Image,
                    Lieux = e.Lieux.Select(l => new
                    {
                        l.Idlieu,
                        l.Nomm,
                        l.emplacement,
                        Zones = l.Zones.Select(z => new
                        {
                            z.IdZone,
                            z.nomZone,
                            z.description,
                            z.prix,
                            Sieges = z.sieges.Select(s => new
                            {
                                s.idSiege,
                                s.numeroS
                            })
                        })
                    })
                })
                .ToListAsync();

            if (events == null)
                return NotFound();

            return Ok(events);
        }


        [HttpPut("updateEvent/{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] Evenements eventObj)
        {
            if (eventObj == null)
                return BadRequest("Event not provided");

            var updateEvent = await _authContext.Events
                .Include(e => e.Lieux)
                .FirstOrDefaultAsync(e => e.IdEvent == id);

            if (updateEvent == null)
                return NotFound("Event not found");

            var location = await _authContext.Lieux.FindAsync(eventObj.Lieux[0].Idlieu); // retoune le lieu avec son id 
            if (location == null)
                return NotFound("Location not found");

            updateEvent.Nomevnt = eventObj.Nomevnt;
            updateEvent.DateEvent = eventObj.DateEvent;
            updateEvent.Image = eventObj.Image;
            updateEvent.Lieux = new List<Lieu> { location }; 

            _authContext.Events.Update(updateEvent);
            await _authContext.SaveChangesAsync();

            return Ok(new { Msg = "Event updated successfully!" });
        }

        [HttpDelete("Delete/{IdEvent}")]
        public async Task<IActionResult> DeleteEvent(int IdEvent)
        {
            if (IdEvent <= 0)
            {
                return BadRequest("Invalid event ID");
            }

            var eventD = await _authContext.Events.FindAsync(IdEvent);
            if (eventD == null)
            {
                return NotFound("Event not found");
            }

            // Start a transaction to ensure all-or-nothing changes
            using var transaction = await _authContext.Database.BeginTransactionAsync();

            try
            {
                // Remove all reservations associated with the event
                var reservations = _authContext.Reservations.Where(r => r.EventID == IdEvent).ToList();
                if (reservations.Any())
                {
                    _authContext.Reservations.RemoveRange(reservations);
                }

                // Remove all zones associated with the event's lieux
                var lieux = _authContext.Lieux.Where(l => l.EvenementId == IdEvent).ToList();
                if (lieux.Any())
                {
                    foreach (var lieu in lieux)
                    {
                        var zones = _authContext.Zones.Where(z => z.Idlieu == lieu.Idlieu).ToList();
                        if (zones.Any())
                        {
                            _authContext.Zones.RemoveRange(zones);
                        }
                    }
                    _authContext.Lieux.RemoveRange(lieux);
                }

                // Finally, remove the event
                _authContext.Events.Remove(eventD);

                await _authContext.SaveChangesAsync();

                // Commit the transaction
                await transaction.CommitAsync();

                return Ok("Event deleted successfully.");
            }
            catch (DbUpdateException ex)
            {
                // Rollback the transaction in case of error
                await transaction.RollbackAsync();

                // Log and handle the error (if necessary)
                return StatusCode(500, $"An error occurred while deleting the event: {ex.Message}");
            }
        }



        [HttpGet("upcoming-events")]
        public async Task<IActionResult> GetUpcomingEvent()
        {
            var nextYear = DateTime.Now.Year + 1;
            var events = await _authContext.Events
                .Where(e => e.DateEvent.Year == nextYear)
                .Select(e => new
                {
                    e.IdEvent,
                    e.Nomevnt,
                    e.typeSport,
                    e.DateEvent,
                    e.Image
                })
                .ToListAsync();

            if (!events.Any())
                return NotFound("No events found for next year");

            return Ok(events);
        }





    }
}
