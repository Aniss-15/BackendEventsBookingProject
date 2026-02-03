using GestionEvents.Models;
using GestionEvents.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Reserv : ControllerBase
    {
        private readonly AppDbContext _authC;

        public Reserv(AppDbContext authC)
        {
            _authC = authC;
        }
        [HttpPost("Reserver")]
        public async Task<ActionResult> RéserverSiège(int userId, int zoneId, int numsiege, int eventId, int numeroS)
        {
            try
            {
                // Retourne la zone avec les sièges
                var zone = await _authC.Zones.Include(z => z.sieges).FirstOrDefaultAsync(z => z.IdZone == zoneId);
                if (zone == null)
                {
                    return NotFound("Zone not found");
                }

                var siege = zone.sieges.FirstOrDefault(s => s.numeroSiege.Contains(numsiege));
                if (siege == null)
                {
                    return NotFound("Seat not found");
                }
                if (!siege.numeroSiege.Contains(numeroS))
                {
                    return BadRequest("Seat number not found");
                }

                var eventItem = await _authC.Events.FindAsync(eventId);
                if (eventItem == null)
                {
                    return NotFound("Event not found");
                }

                // Vérifier si le siège est déjà réservé pour l'événement
                var existingReservation = await _authC.Reservations
                    .FirstOrDefaultAsync(r => r.SiegeID == siege.idSiege && r.EventID == eventId && r.NumeroS == numeroS);
                if (existingReservation != null)
                {
                    return BadRequest("Seat is already reserved");
                }

                // Vérifier si l'utilisateur a déjà une réservation pour le même événement dans une autre zone
                var userReservations = await _authC.Reservations
                    .Include(r => r.Zone)
                    .Where(r => r.id == userId && r.EventID == eventId && r.ZoneID != zoneId)
                    .ToListAsync();

                if (userReservations.Any())
                {
                    return BadRequest("User has already reserved a seat for this event in another zone");
                }

                // Vérifier si l'utilisateur a déjà réservé deux sièges pour l'événement
                var userTotalReservations = await _authC.Reservations
                    .Where(r => r.id == userId && r.EventID == eventId)
                    .CountAsync();

                if (userTotalReservations >= 2)
                {
                    return BadRequest("User has already reserved the maximum of two seats for this event");
                }

                // Créer une nouvelle réservation
                var reservation = new Reservation
                {
                    id = userId,
                    ZoneID = zoneId,
                    SiegeID = siege.idSiege,
                    EventID = eventId,
                    NumeroS = numeroS
                };

                _authC.Reservations.Add(reservation);
                var updatedNumeroSiege = siege.numeroSiege.Where(n => n != numeroS).ToList();
                siege.numeroSiege = updatedNumeroSiege;

                _authC.Sieges.Update(siege);
                await _authC.SaveChangesAsync();

                return CreatedAtAction("reservation success", new { id = reservation.IdRes }, reservation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }


        [HttpGet("GetReservations")]
            public async Task<ActionResult<IEnumerable<object>>> GetReservations()
            {
                try
                {
                    var reservations = await _authC.Reservations
                        .Include(r => r.User)
                        .Include(r => r.Zone)
                        .Include(r => r.evenement)
                        .Select(r => new
                        {
                            r.IdRes,
                            r.id,
                            r.ZoneID,
                            r.SiegeID,
                            r.EventID,
                            r.NumeroS, 
                UserName = r.User.Firstname
            })
                        .ToListAsync();

                    return Ok(reservations);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"An error occurred: {ex.Message}");
                }
            }

        }

    }
