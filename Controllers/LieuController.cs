using GestionEvents.Models;
using GestionEvents.Tools;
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
    public class LieuController : ControllerBase
    {
        private readonly AppDbContext _authcontext;

        public LieuController(AppDbContext authcontext)
        {
            _authcontext = authcontext;
        }

        [HttpPost("createLieuu")]
        public async Task<IActionResult> addlieu([FromBody] Lieu lieuObj)
        {
            if (lieuObj == null)
            {
                return BadRequest("lieu is required");
            }

            await _authcontext.Lieux.AddAsync(lieuObj);
            await _authcontext.SaveChangesAsync();
            return Ok(new { Msg = "lieu added successfully." });

        }


    }
  
}
