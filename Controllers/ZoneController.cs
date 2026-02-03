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
    public class ZoneController : ControllerBase
    {
        private readonly AppDbContext _authContext;

        public ZoneController(AppDbContext authContext)
        {
            _authContext = authContext;
        }
        [HttpPost("addZone")]
        public async Task<IActionResult> ajouterZone([FromBody] Zone zone)
        {
            if (zone == null)
                BadRequest("zone not found ");
            if (zone.sieges == null || !zone.sieges.Any())
                return BadRequest("Zone must contain sieges.");

            try
            {
                var siege = new List<Siege>(); 
                foreach(var siegeobj in zone.sieges)
                {
                    var existeSiege = await _authContext.Sieges.FindAsync(siegeobj.idSiege);
                    if (existeSiege != null)
                    {
                        siege.Add(existeSiege);
                    }
                    else
                    {
                        return BadRequest($"siege avec Id {siegeobj.idSiege} n'existe pas.");
                    }
                }
                zone.sieges = siege;
                await _authContext.AddAsync(zone);
                await _authContext.SaveChangesAsync();
                return Ok(new { Msg = "Zone Added successfully." });
            }
            catch (DbUpdateException ex)
            {

                return StatusCode(500, $"An error occurred while adding the lieu");
            }

        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> updateZone(int id, [FromBody] Zone updatedZone)
        {
            if (updatedZone == null)
            {
                return BadRequest("Invalid updatedZone object.");
            }

            if (string.IsNullOrEmpty(updatedZone.description) || string.IsNullOrEmpty(updatedZone.nomZone))
            {
                return BadRequest("Invalid updatedZone properties.");
            }

            try
            {
                var existing = await _authContext.Zones.Include(S => S.sieges).FirstOrDefaultAsync(s => s.IdZone == id);
                if (existing == null)
                {
                    return NotFound("Zone not found.");
                }

                existing.nomZone = updatedZone.nomZone;
                existing.description = updatedZone.description;
                existing.prix = updatedZone.prix;

                if (updatedZone.sieges == null)
                {
                    return BadRequest("sieges collection is null.");
                }

                var newSiegs = new List<Siege>();
                foreach (var siegObj in updatedZone.sieges)
                {
                    if (siegObj == null)
                    {
                        return BadRequest("One of the sieges objects is null.");
                    }

                    var existingsiege = await _authContext.Sieges.FindAsync(siegObj.idSiege);
                    if (existingsiege != null)
                    {
                        newSiegs.Add(existingsiege);
                    }
                    else
                    {
                        return BadRequest($"Siege with Id {siegObj.idSiege} does not exist.");
                    }
                }

                existing.sieges.Clear();
                existing.sieges.AddRange(newSiegs);

                _authContext.Zones.Update(existing);
                await _authContext.SaveChangesAsync();
                return Ok(existing);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }
        [HttpGet("getZones")]
        public async Task<IActionResult> GetZones()
        {
            try
            {
                var zones = await _authContext.Zones
                    .Include(z => z.sieges)
                    .ToListAsync();

                if (zones == null || !zones.Any())
                {
                    return NotFound("No zones found.");
                }

                return Ok(zones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteZone(int id)
        {
            try
            {
                var zone = await _authContext.Zones
                    .Include(z => z.sieges)
                    .FirstOrDefaultAsync(z => z.IdZone == id);

                if (zone == null)
                {
                    return NotFound("Zone not found.");
                }

                // Detach the sieges from the zone
                foreach (var siege in zone.sieges)
                {
                    siege.IdZone = null;
                }

                _authContext.Zones.Remove(zone);
                await _authContext.SaveChangesAsync();

                return Ok(new { Msg = "Zone deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }
    }




}

