using System.ComponentModel.DataAnnotations;
using TaskManager.API.Models;

namespace TaskManager.API.DTOs;

public class UpdateTaskDto
{
    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required, EnumDataType(typeof(TaskItemStatus))]
    public TaskItemStatus? Status { get; set; }

    [Required, EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; set; }
    [Required]
    public DateTime? DueDate { get; set; }
    public int? CategoryId { get; set; }
    public string? AssignedToId { get; set; }
    [Required]
    public byte[]? RowVersion { get; set; }
}