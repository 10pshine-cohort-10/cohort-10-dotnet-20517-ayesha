namespace TaskManager.API.DTOs;

public class DashboardSummaryDto
{
    public int TotalTasks { get; set; }

    public int PendingTasks { get; set; }

    public int InProgressTasks { get; set; }

    public int CompletedTasks { get; set; }

    public int OnHoldTasks { get; set; }

    public int OverdueTasks { get; set; }

    public int DueTodayTasks { get; set; }

    public int HighPriorityTasks { get; set; }
}