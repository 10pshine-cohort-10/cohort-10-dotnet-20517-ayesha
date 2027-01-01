using System.ComponentModel.DataAnnotations;

namespace TaskManager.API.DTOs;

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
public class CreateCategoryDto{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name {get;set ;} = string.Empty;
}
public class UpdateCategoryDto{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name {get;set ;} = string.Empty;
}
