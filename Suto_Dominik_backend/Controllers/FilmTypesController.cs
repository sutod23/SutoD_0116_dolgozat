using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Suto_Dominik_backend.Models;

namespace Suto_Dominik_backend.Controllers
{
    [Route("api/filmtypes")]
    [ApiController]
    public class FilmTypesController : ControllerBase
    {
        private readonly CinemadbContext _context;

        public FilmTypesController(CinemadbContext context)
        {
            _context = context;
        }

        [HttpGet("feladat11")]
        public async Task<IActionResult> GetFilmTypesWithMovies()
        {
            try
            {
                var filmTypes = await _context.FilmTypes
                    .Include(ft => ft.Movies)
                    .ToListAsync();

                return Ok(filmTypes);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
