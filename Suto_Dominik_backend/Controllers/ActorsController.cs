using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suto_Dominik_backend.Models;

namespace Suto_Dominik_backend.Controllers
{
    [Route("api/actors")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly CinemadbContext _context;

        public ActorsController(CinemadbContext context)
        {
            _context = context;
        }

        [HttpGet("feladat9/{name}")]
        public async Task<IActionResult> GetActorWithMovies(string name)
        {
            var actor = await _context.Actors
                .Include(a => a.Movies)
                .FirstOrDefaultAsync(a => a.ActorName == name);

            if (actor == null)
            {
                return NotFound();
            }

            return Ok(actor);
        }

        [HttpGet("feladat12")]
        public async Task<IActionResult> GetActorsCount()
        {
            try
            {
                var count = await _context.Actors.CountAsync();
                return Ok($"Színészek száma: {count}");
            }
            catch
            {
                return BadRequest("Nem lehet csatlakozni az adatbázishoz!");
            }
        }
    }
}
