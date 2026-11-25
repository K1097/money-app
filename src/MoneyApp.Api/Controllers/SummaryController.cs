using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoneyApp.Api.Data;
using MoneyApp.Api.Dtos;
using MoneyApp.Api.Services;

namespace MoneyApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/summary")]
public class SummaryController : ApiControllerBase
{
    private readonly AppDbContext _db;
    private readonly SummaryService _summary;

    public SummaryController(AppDbContext db, SummaryService summary)
    {
        _db = db;
        _summary = summary;
    }

    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlySummaryResponse>> Monthly(
        [FromQuery, Range(1900, 3000)] int year, [FromQuery, Range(1, 12)] int month)
    {
        var uid = CurrentUserId;
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1);
        var expenses = await _db.Expenses
            .Where(e => e.UserId == uid && e.SpentOn >= from && e.SpentOn < to)
            .ToListAsync();
        return _summary.Monthly(expenses, year, month);
    }
}
