using GestionEvents.Models;
using GestionEvents.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionEvents.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LieeuuController : ControllerBase
    {
        private readonly AppDbContext _authContext;
        private readonly ILogger<LieeuuController> _logger;

        public LieeuuController(AppDbContext authContext, ILogger<LieeuuController> logger)
        {
            _authContext = authContext;
            _logger = logger;
        }

        [HttpPost("AddLieu")]
        public async Task<IActionResult> AjouteLieu([FromBody] Lieu lieuObj)
        {
            if (lieuObj == null || string.IsNullOrEmpty(lieuObj.Nomm) || string.IsNullOrEmpty(lieuObj.emplacement))
            {
                return BadRequest(".");
            }

            if (lieuObj.Zones == null || !lieuObj.Zones.Any())
            {
                return BadRequest("Au moins une zone est requise.");
            }

            try
            {
                var zones = new List<Zone>();
                foreach (var zoneObj in lieuObj.Zones)
                {
                    var existingZone = await _authContext.Zones.FindAsync(zoneObj.IdZone);
                    if (existingZone != null)
                    {
                        zones.Add(existingZone);
                    }
                    else
                    {
                        return BadRequest($"Zone avec Id {zoneObj.IdZone} n'existe pas.");
                    }
                }

                lieuObj.Zones = zones;

                _authContext.Lieux.Add(lieuObj);
                await _authContext.SaveChangesAsync();
                return Ok(lieuObj);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding the lieu.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }


        [HttpDelete("supp/{id}")]
        public async Task<IActionResult> DeleteLieu(int id)
        {
            var lieu = await _authContext.Lieux.FindAsync(id);
            if (lieu == null)
            {
                return NotFound("Lieu not found.");
            }

            // Dissociate related Zones
            var relatedZones = _authContext.Zones.Where(z => z.Idlieu == id);
            foreach (var zone in relatedZones)
            {
                zone.Idlieu = null;
                _authContext.Zones.Update(zone);
            }

            _authContext.Lieux.Remove(lieu);
            await _authContext.SaveChangesAsync();

            return Ok("Lieu deleted successfully.");
        }

        [HttpGet("allLieu")]
        public async Task<IActionResult> GetAllLieux()
        {
            var lieux = await _authContext.Lieux
          .Include(l => l.Zones)
          .ToListAsync();

            if (lieux == null || !lieux.Any())
            {
                return NotFound(new { Message = "No lieu found." });
            }

            return Ok(lieux);
        }
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateLieu(int id, [FromBody] Lieu updatedLieu)
        {
            if (updatedLieu == null)
            {
                return BadRequest("Invalid updatedLieu object.");
            }

            if (string.IsNullOrEmpty(updatedLieu.Nomm) || string.IsNullOrEmpty(updatedLieu.emplacement))
            {
                return BadRequest("Invalid updatedLieu properties.");
            }   

            try
            {
                var existingLieu = await _authContext.Lieux.Include(l => l.Zones).FirstOrDefaultAsync(l => l.Idlieu == id);
                if (existingLieu == null)
                {
                    return NotFound("Lieu not found.");
                }

                existingLieu.Nomm = updatedLieu.Nomm;
                existingLieu.emplacement = updatedLieu.emplacement;

                // Handle updating zones
                if (updatedLieu.Zones == null)
                {
                    return BadRequest("Zones collection is null.");
                }

                var newZones = new List<Zone>();
                foreach (var zoneObj in updatedLieu.Zones)
                {
                    if (zoneObj == null)
                    {
                        return BadRequest("One of the zone objects is null.");
                    }

                    var existingZone = await _authContext.Zones.FindAsync(zoneObj.IdZone);
                    if (existingZone != null)
                    {
                        newZones.Add(existingZone);
                    }
                    else
                    {
                        return BadRequest($"Zone with Id {zoneObj.IdZone} does not exist.");
                    }
                }

                existingLieu.Zones.Clear();
                existingLieu.Zones.AddRange(newZones);

                _authContext.Lieux.Update(existingLieu);
                await _authContext.SaveChangesAsync();
                return Ok(existingLieu);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the lieu.");
                return StatusCode(500, "Internal server error. Please try again later.");
            }
        }


    }
}


