namespace TaskManager.API.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}