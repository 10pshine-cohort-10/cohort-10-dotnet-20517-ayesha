using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.Categories
            .Where(c => !c.IsDeleted)
            .Select(c => new CategoryResponseDto { Id = c.Id, Name = c.Name, RowVersion = c.RowVersion })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var name = dto.Name.Trim();

        if (name.Length < 2)
            return BadRequest("Name must be at least 2 characters.");

        if (await _context.Categories.AnyAsync(c => !c.IsDeleted && c.Name == name))
            return Conflict(new { message = "Category already exists." });

        var category = new Category { Name = name };
        _context.Categories.Add(category);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Category already exists." });
        }

        return StatusCode(201, new CategoryResponseDto { Id = category.Id, Name = category.Name, RowVersion = category.RowVersion });
    }

 [HttpPut("{id}")]
 [Authorize(Roles = "Admin")]
 public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
{
    await using var transaction = _context.Database.IsRelational()
        ? await _context.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable)
        : null;

    var query = _context.Database.IsRelational()
        ? _context.Categories.FromSqlInterpolated(
            $"SELECT * FROM [Categories] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id}")
        : _context.Categories;

    var category = await query.FirstOrDefaultAsync(c => c.Id == id);

    if (category == null)
        return NotFound();

    var name = dto.Name.Trim();

    if (name.Length < 2)
        return BadRequest("Name must be at least 2 characters.");

    _context.Entry(category).Property(c => c.RowVersion).OriginalValue = dto.RowVersion;

    if (await _context.Categories.AnyAsync(c =>
        c.Id != id && !c.IsDeleted && c.Name == name))
    {
        return Conflict(new { message = "Category already exists." });
    }

    category.Name = name;

    try
    {
        await _context.SaveChangesAsync();

        if (transaction != null)
            await transaction.CommitAsync();

        return Ok(new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            RowVersion = category.RowVersion
        });
    }
    catch (DbUpdateConcurrencyException)
    {
        return Conflict(new
        {
            message = "Category was changed by someone else. Reload and try again."
        });
    }
    catch (DbUpdateException ex)
        when (ex.InnerException is SqlException { Number: 2601 or 2627 })
    {
        return Conflict(new { message = "Category already exists." });
    }
}



        [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var transaction = _context.Database.IsRelational() ? await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable) : null;

        var query = _context.Database.IsRelational()
     ? _context.Categories.FromSqlInterpolated(
        $"SELECT * FROM [Categories] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {id}")
     : _context.Categories;

     var category = await query.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        if (category == null)
            return NotFound();

        if (await _context.Tasks.AnyAsync(t => t.CategoryId == id && !t.IsDeleted))
            return Conflict(new { message = "Category has active tasks." });

        category.IsDeleted = true;

        try
        {
            await _context.SaveChangesAsync();
            if (transaction != null) await transaction.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Category was changed by someone else. Reload and try again." });
        }

        return NoContent();
    }
}
