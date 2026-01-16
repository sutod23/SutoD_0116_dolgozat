using Microsoft.AspNetCore.Mvc;
using Suto_Dominik_backend.Models;

namespace Suto_Dominik_backend.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly CinemadbContext _context;
        private readonly IConfiguration _configuration;

        public BooksController(CinemadbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("feladat13")]
        public async Task<IActionResult> AddMovie([FromQuery] string uid, [FromBody] Movie movie)
        {
            // 1) Jogosultság ellenőrzés
            var jid = _configuration["JID"];

            if (uid != jid)
            {
                return Unauthorized("Nincs jogosultsága új film felvételéhez!");
            }

            // 2) Mentés
            try
            {
                _context.Movies.Add(movie);
                await _context.SaveChangesAsync();

                // 201 Created + JSON üzenet
                return StatusCode(201, new { message = "Film hozzáadása sikeresen megtörtént." });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
