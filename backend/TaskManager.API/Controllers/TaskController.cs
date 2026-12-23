using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private IQueryable<TaskItem> VisibleTasks() =>
        _context.Tasks.Where(t =>
            User.IsInRole("Admin") ||
            t.CreatedByUserId == CurrentUserId ||
            t.AssignedToUserId == CurrentUserId);

    private static TaskResponseDto ToResponse(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        Priority = t.Priority,
        DueDate = t.DueDate,
        CategoryId = t.CategoryId,
        AssignedToId = t.AssignedToUserId,
        CreatedById = t.CreatedByUserId
    };

    // CREATE TASK
    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var assignedToId = dto.AssignedToId ?? CurrentUserId;

        // Validate assigned user
        var userExists = await _context.Users.AnyAsync(u =>
            u.Id == assignedToId && !u.IsDeleted);

        if (!userExists)
            return BadRequest("Assigned user does not exist or is inactive.");

        // Validate category if provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId.Value);

            if (!categoryExists)
                return BadRequest("Category does not exist or is deleted.");
        }

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            Priority = dto.Priority,
            DueDate = dto.DueDate!.Value,
            CategoryId = dto.CategoryId,
            AssignedToUserId = assignedToId,
            CreatedByUserId = CurrentUserId
        };

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync();

        return StatusCode(201, ToResponse(task));
    }

    // GET ALL TASKS
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await VisibleTasks().ToListAsync();

        return Ok(tasks.Select(ToResponse));
    }

    // GET TASK BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await VisibleTasks()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound();

        return Ok(ToResponse(task));
    }

    // UPDATE TASK
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var task = await VisibleTasks()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound();

        // Validate assigned user if provided
        if (dto.AssignedToId != null)
        {
            var userExists = await _context.Users.AnyAsync(u =>
                u.Id == dto.AssignedToId && !u.IsDeleted);

            if (!userExists)
                return BadRequest("Assigned user does not exist or is inactive.");
        }

        // Validate category if provided
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId.Value);

            if (!categoryExists)
                return BadRequest("Category does not exist or is deleted.");
        }

        task.Title = dto.Title;
        task.Description = dto.Description ?? string.Empty;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate!.Value;
        task.CategoryId = dto.CategoryId;

        if (dto.AssignedToId != null)
            task.AssignedToUserId = dto.AssignedToId;

        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(ToResponse(task));
    }

    // DELETE TASK (SOFT DELETE)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await VisibleTasks()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound();

        if (!User.IsInRole("Admin") &&
            task.CreatedByUserId != CurrentUserId)
        {
            return Forbid();
        }

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}