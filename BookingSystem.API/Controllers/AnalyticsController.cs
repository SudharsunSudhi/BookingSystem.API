using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookingSystem.API.Data;

namespace BookingSystem.API.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AnalyticsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly()
    {
        var data = await _context.Bookings
            .GroupBy(b => new { b.Start.Year, b.Start.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalBookings = g.Count(),
                TotalHours = g.Sum(x =>
                    EF.Functions.DateDiffMinute(x.Start, x.End)) / 60.0
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        return Ok(data);
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> Revenue()
    {
        const double ratePerHour = 500;

        var revenue = await _context.Bookings
            .SumAsync(b =>
                EF.Functions.DateDiffMinute(b.Start, b.End) / 60.0 * ratePerHour);

        return Ok(new { revenue });
    }
}