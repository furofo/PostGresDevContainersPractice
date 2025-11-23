using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostgresAirApp;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PostgresAirApp.Controllers;

[ApiController]
[Route("[controller]")]
public class AirportController : ControllerBase
{
    private readonly PostgresAirContext _context;

    public AirportController(PostgresAirContext context)
    {
        _context = context;
    }

    // GET /airport
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Airport>>> GetAirports(
        [FromQuery] string? city = null,
        [FromQuery] string? code = null,
        [FromQuery] int limit = 10)
    {
        var query = _context.Airports.AsQueryable();

        // Filter by city if provided
        if (!string.IsNullOrEmpty(city))
        {
            query = query.Where(a => a.City.ToLower().Contains(city.ToLower()));
        }

        // Filter by airport code if provided
        if (!string.IsNullOrEmpty(code))
        {
            query = query.Where(a => a.AirportCode.ToLower().Contains(code.ToLower()));
        }

        var airports = await query
            .Take(limit)
            .ToListAsync();

        return Ok(airports);
    }

    // GET /airport/{code}
    [HttpGet("{code}")]
    public async Task<ActionResult<Airport>> GetAirport(string code)
    {
        var airport = await _context.Airports
            .FirstOrDefaultAsync(a => a.AirportCode.ToLower() == code.ToLower());

        if (airport == null)
        {
            return NotFound(new { message = $"Airport with code '{code}' not found" });
        }

        return Ok(airport);
    }
}
