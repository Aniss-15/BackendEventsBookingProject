using GestionEvents.Helpers;
using GestionEvents.Models;
using GestionEvents.Tools;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GestionEvents.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _authContext;

        public UserController(AppDbContext authContext)
        {
            _authContext = authContext;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User userObj)
        {
            if (userObj == null)
            {
                return BadRequest("User object is required.");
            }

            if (string.IsNullOrEmpty(userObj.Email) || string.IsNullOrEmpty(userObj.Password))
            {
                return BadRequest("Email and password are required.");
            }

            var user = await _authContext.Users
                .FirstOrDefaultAsync(x => x.Email == userObj.Email);

            if (user == null)
            {
                return NotFound(new { Message = "User not found or incorrect credentials" });
            }

            if(!PasswordHelper.VerifyPassword(userObj.Password , user.Password))
            {
                return BadRequest(new { msg = "Password is incorrect " });
            }
            user.Token = CreateJwt(user);

            return Ok(new {
                Token = user.Token,
                Msg = "Login success"
            }); ;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUser([FromBody] User userObj)
        {
            if (userObj == null)
            {
                return BadRequest("User data is missing.");
            }
            if (await checkemail(userObj.Email))
                return BadRequest(new { Message = "Email already exist !" });


            var cinExists = await checkCin(userObj.NumCIN.Value);
            if (cinExists)
            {
                return BadRequest(new { Message = "Num CIN already exists!" });
            }

            try
            {
                
                userObj.Password = PasswordHelper.HashPassword(userObj.Password);
                userObj.Token = "";
                await _authContext.Users.AddAsync(userObj);
                await _authContext.SaveChangesAsync();
                return Ok(new { Msg = "User registered successfully." });
            }
            catch (DbUpdateException ex)
            {
                
                return StatusCode(500, "An error occurred while registering the user.");
            }
        }
        private Task<bool> checkemail(string email)
            => _authContext.Users.AnyAsync(x => x.Email == email);

        private Task<bool> checkCin(long cin)
           => _authContext.Users.AnyAsync(x => x.NumCIN == cin);


        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] User updatedUser)
        {
            if (updatedUser == null)
            {
                return BadRequest("User data is required.");
            }

            var user = await _authContext.Users
                .FirstOrDefaultAsync(u => u.id == id);

            if (user == null)
            {
                return NotFound(new { Message = "User not found." });
            }

            user.Firstname = updatedUser.Firstname ?? user.Firstname;
            user.LastName = updatedUser.LastName ?? user.LastName;
            user.Email = updatedUser.Email ?? user.Email;
            if (updatedUser.NumCIN.HasValue)  // check si numcin a une valeur 
                user.NumCIN = updatedUser.NumCIN.Value;
            user.Password = updatedUser.Password ?? user.Password;
            try
            {
                _authContext.Users.Update(user);
                await _authContext.SaveChangesAsync();
                return Ok(new { Msg = "User updated successfully." });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, "An error occurred while updating the user.");
            }
        }

        [Authorize]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var query = "SELECT * FROM dbo.users";
                var users = await _authContext.Users.FromSqlRaw(query).ToListAsync();

                if (users == null || !users.Any())
                {
                    return NotFound(new { Message = "No users found." });
                }

                return Ok(users);
            }
            catch (DbUpdateException ex)
            {
               
                return StatusCode(500, "An error occurred while retrieving users using SQL query.");
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _authContext.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            // Find related reservations and delete them
            var reservations = await _authContext.Reservations.Where(r => r.id == id).ToListAsync();
            if (reservations.Any())
            {
                _authContext.Reservations.RemoveRange(reservations);
            }

            // Delete the user
            _authContext.Users.Remove(user);

            try
            {
                await _authContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Log the error or handle it appropriately
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

            return Ok("User deleted successfully.");
        }
        private string CreateJwt(User user)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? "yourfallbacksecretkey12345678901234");

            var identity = new ClaimsIdentity(new Claim[]
            {
        new Claim(ClaimTypes.Role, user.Roles),
        new Claim(ClaimTypes.Name, $"{user.Firstname}")
            });

            var credentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = identity,
                Expires = DateTime.Now.AddDays(5),
                SigningCredentials = credentials,
                Issuer = "yourIssuer", // Add Issuer
                Audience = "yourAudience" // Add Audience
            };
            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }


    }

}
