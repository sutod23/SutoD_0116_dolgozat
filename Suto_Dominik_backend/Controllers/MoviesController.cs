using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suto_Dominik_backend.Models;

namespace Suto_Dominik_backend.Controllers
{
    [Route("api/movies")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly CinemadbContext _context;

        public MoviesController(CinemadbContext context)
        {
            _context = context;
        }

        [HttpGet("feladat10")]
        public async Task<IActionResult> GetAllMovies()
        {
            try
            {
                var movies = await _context.Movies.ToListAsync();
                return Ok(movies);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
