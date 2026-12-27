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
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TimeProvider _clock;
    public DashboardController(AppDbContext context , TimeProvider clock)
    {
        _context = context;
        _clock = clock;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(
        CancellationToken cancellationToken)
    {
        var today = _clock.GetUtcNow().UtcDateTime.Date;
        var tomorrow = today.AddDays(1);

        IQueryable<TaskItem> tasks = _context.Tasks
            .AsNoTracking();

        
        if (!User.IsInRole("Admin"))
        {
            tasks = tasks.Where(t =>
                t.CreatedByUserId == CurrentUserId ||
                t.AssignedToUserId == CurrentUserId);
        }

        var summary = await tasks
            .GroupBy(t => 1)
            .Select(g => new DashboardSummaryDto
            {
                TotalTasks = g.Count(),

                PendingTasks = g.Count(t =>
                    t.Status == TaskItemStatus.Pending),

                InProgressTasks = g.Count(t =>
                    t.Status == TaskItemStatus.InProgress),

                CompletedTasks = g.Count(t =>
                    t.Status == TaskItemStatus.Completed),

                OnHoldTasks = g.Count(t =>
                    t.Status == TaskItemStatus.OnHold),

                OverdueTasks = g.Count(t =>
                    t.DueDate < today &&
                    t.Status != TaskItemStatus.Completed),

                DueTodayTasks = g.Count(t =>
                    t.DueDate >= today &&
                    t.DueDate < tomorrow &&
                    t.Status != TaskItemStatus.Completed),

                HighPriorityTasks = g.Count(t =>
                    t.Priority == TaskPriority.High)
            })
            .SingleOrDefaultAsync(cancellationToken);

        return Ok(summary ?? new DashboardSummaryDto());
    }
}