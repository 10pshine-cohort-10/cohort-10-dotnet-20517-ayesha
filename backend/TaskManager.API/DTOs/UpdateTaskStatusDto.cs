using System.ComponentModel.DataAnnotations;
using TaskManager.API.Models;

namespace TaskManager.API.DTOs;

public class UpdateTaskStatusDto
{
    [Required, EnumDataType(typeof(TaskItemStatus))]
    public TaskItemStatus? Status { get; set; }

    [Required]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}