using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoneyApp.Api.Data;
using MoneyApp.Api.Dtos;
using MoneyApp.Api.Models;

namespace MoneyApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly AppDbContext _db;
    public ExpensesController(AppDbContext db) => _db = db;

    private static ExpenseResponse ToDto(Expense e) => new(e.Id, e.CategoryId, e.Amount, e.SpentOn, e.Note);

    private Task<bool> OwnsCategory(int categoryId)
    {
        var uid = CurrentUserId;
        return _db.Categories.AnyAsync(c => c.Id == categoryId && c.UserId == uid);
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponse>>> List()
    {
        var uid = CurrentUserId;
        var items = await _db.Expenses.Where(e => e.UserId == uid)
            .OrderByDescending(e => e.SpentOn).ThenByDescending(e => e.Id).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseResponse>> Get(int id)
    {
        var uid = CurrentUserId;
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        return e is null ? NotFound() : ToDto(e);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Create(ExpenseRequest req)
    {
        if (!await OwnsCategory(req.CategoryId))
            return BadRequest(new ProblemDetails { Title = "Unknown categoryId." });
        var e = new Expense
        {
            UserId = CurrentUserId,
            CategoryId = req.CategoryId,
            Amount = req.Amount,
            SpentOn = req.SpentOn!.Value,
            Note = req.Note,
        };
        _db.Expenses.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = e.Id }, ToDto(e));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExpenseResponse>> Update(int id, ExpenseRequest req)
    {
        var uid = CurrentUserId;
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (e is null) return NotFound();
        if (!await OwnsCategory(req.CategoryId))
            return BadRequest(new ProblemDetails { Title = "Unknown categoryId." });
        e.CategoryId = req.CategoryId;
        e.Amount = req.Amount;
        e.SpentOn = req.SpentOn!.Value;
        e.Note = req.Note;
        await _db.SaveChangesAsync();
        return ToDto(e);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var uid = CurrentUserId;
        var e = await _db.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);
        if (e is null) return NotFound();
        _db.Expenses.Remove(e);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
