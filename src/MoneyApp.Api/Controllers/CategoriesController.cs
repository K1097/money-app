using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoneyApp.Api.Data;
using MoneyApp.Api.Dtos;
using MoneyApp.Api.Models;

namespace MoneyApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/categories")]
public class CategoriesController : ApiControllerBase
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<CategoryResponse>>> List()
    {
        var uid = CurrentUserId;
        return await _db.Categories.Where(c => c.UserId == uid).OrderBy(c => c.Id)
            .Select(c => new CategoryResponse(c.Id, c.Name)).ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> Create(CategoryRequest req)
    {
        var uid = CurrentUserId;
        var name = req.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.UserId == uid && c.Name == name))
            return Conflict(new ProblemDetails { Title = "Category already exists." });
        var c = new Category { UserId = uid, Name = name };
        _db.Categories.Add(c);
        await _db.SaveChangesAsync();
        return StatusCode(StatusCodes.Status201Created, new CategoryResponse(c.Id, c.Name));
    }
}
