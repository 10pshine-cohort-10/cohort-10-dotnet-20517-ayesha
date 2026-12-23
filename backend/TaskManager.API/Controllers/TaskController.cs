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

    public TasksController(AppDbContext context) => _context = context;

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private IQueryable<TaskItem> VisibleTasks() =>
        _context.Tasks.Where(t => !t.IsDeleted && (User.IsInRole("Admin")
            || t.CreatedByUserId == CurrentUserId || t.AssignedToUserId == CurrentUserId));

    private static TaskResponseDto ToResponse(TaskItem t) => new()
    {
        Id = t.Id, Title = t.Title, Description = t.Description,
        Status = t.Status, Priority = t.Priority, DueDate = t.DueDate,
        CategoryId = t.CategoryId, AssignedToId = t.AssignedToUserId,
        CreatedById = t.CreatedByUserId
    };

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description ?? string.Empty,
            Priority = dto.Priority,
            DueDate = dto.DueDate!.Value,
            CategoryId = dto.CategoryId,
            AssignedToUserId = dto.AssignedToId ?? CurrentUserId,  // khali ho to khud ko
            CreatedByUserId = CurrentUserId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return StatusCode(201, ToResponse(task));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok((await VisibleTasks().ToListAsync()).Select(ToResponse));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await VisibleTasks().FirstOrDefaultAsync(t => t.Id == id);
        return task == null ? NotFound() : Ok(ToResponse(task));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var task = await VisibleTasks().FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return NotFound();

        task.Title = dto.Title;
        task.Description = dto.Description ?? string.Empty;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate!.Value;
        task.CategoryId = dto.CategoryId;
        task.AssignedToUserId = dto.AssignedToId ?? task.AssignedToUserId;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(ToResponse(task));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await VisibleTasks().FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return NotFound();
        if (!User.IsInRole("Admin") && task.CreatedByUserId != CurrentUserId)
            return Forbid();

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}