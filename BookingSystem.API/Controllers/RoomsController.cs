using Microsoft.AspNetCore.Mvc;
using BookingSystem.API.Data;

namespace BookingSystem.API.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetRooms()
    {
        return Ok(_context.Rooms.ToList());
    }
}