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
    public class SiegeController : ControllerBase
    {
        private readonly AppDbContext _authContext;
        private readonly ILogger<SiegeController> _logger;

        public SiegeController(AppDbContext authContext, ILogger<SiegeController> logger)
        {
            _authContext = authContext;
            _logger = logger;
        }

        [HttpPost("addSiege")]
        public async Task<IActionResult> AjouterSiege([FromBody] Siege siege)
        {
            if (siege == null)
                return BadRequest("Invalid input");

            try
            {
                _authContext.Sieges.Add(siege);
                await _authContext.SaveChangesAsync();
                return Ok(siege); 
            }
            catch (Exception ex)
            {
                
                _logger.LogError(ex, "An error occurred while adding a new Siege.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
        [HttpGet("listSiege")]
        public async Task<IActionResult> ListSiege()
        {
           
                var sieges = await _authContext.Sieges.ToListAsync();
                return Ok(sieges);
           
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateSiege(int id, [FromBody] Siege siege)
        {
            if (siege == null || id != siege.idSiege)
                return BadRequest("Invalid input");

            try
            {
                var siegeexiste = await _authContext.Sieges.FindAsync(id);
                if (siegeexiste == null)
                    return NotFound("Siege not found");

                siegeexiste.numeroSiege= siege.numeroSiege;
                siegeexiste.numeroS = siege.numeroS;


                _authContext.Sieges.Update(siegeexiste);
                await _authContext.SaveChangesAsync();

                return Ok(siegeexiste);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the Siege.");
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

    }
}
    
