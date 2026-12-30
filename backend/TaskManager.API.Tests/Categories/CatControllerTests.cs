using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Controllers;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using TaskManager.API.Models;

namespace TaskManager.API.Tests.Categories;

public class CategoriesControllerTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAll_ReturnsOnlyActiveCategories()
    {
        using var context = CreateContext();

        context.Categories.AddRange(
            new Category { Name = "Development" },
            new Category { Name = "Design", IsDeleted = true }
        );

        await context.SaveChangesAsync();

        var controller = new CategoriesController(context);

        var result = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var categories = Assert.IsType<IEnumerable<CategoryResponseDto>>(
     okResult.Value, exactMatch: false);

        Assert.Single(categories);
        Assert.Equal("Development", categories.First().Name);
    }

    [Fact]
    public async Task Create_WithValidCategory_ReturnsCreatedCategory()
    {
        using var context = CreateContext();
        var controller = new CategoriesController(context);

        var result = await controller.Create(
            new CreateCategoryDto { Name = "Development" });

        var createdResult = Assert.IsType<ObjectResult>(result);

        Assert.Equal(201, createdResult.StatusCode);
        Assert.Equal(1, await context.Categories.CountAsync());
    }

    [Fact]
    public async Task Create_WithDuplicateName_ReturnsConflict()
    {
        using var context = CreateContext();

        context.Categories.Add(new Category { Name = "Development" });
        await context.SaveChangesAsync();

        var controller = new CategoriesController(context);

        var result = await controller.Create(
            new CreateCategoryDto { Name = "Development" });

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Create_WithShortName_ReturnsBadRequest()
    {
        using var context = CreateContext();
        var controller = new CategoriesController(context);

        var result = await controller.Create(
            new CreateCategoryDto { Name = "A" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Update_WithValidCategory_ReturnsUpdatedCategory()
    {
        using var context = CreateContext();

        var category = new Category { Name = "Development" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var controller = new CategoriesController(context);

        var result = await controller.Update(
            category.Id,
            new UpdateCategoryDto { Name = "Programming" });

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<CategoryResponseDto>(okResult.Value);

        Assert.Equal("Programming", response.Name);
    }

    [Fact]
    public async Task Update_WithNonexistentId_ReturnsNotFound()
    {
        using var context = CreateContext();
        var controller = new CategoriesController(context);

        var result = await controller.Update(
            999,
            new UpdateCategoryDto { Name = "Programming" });

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_WithValidCategory_SoftDeletesCategory()
    {
        using var context = CreateContext();

        var category = new Category { Name = "Development" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var controller = new CategoriesController(context);

        var result = await controller.Delete(category.Id);

        Assert.IsType<NoContentResult>(result);
        Assert.True(await context.Categories
            .IgnoreQueryFilters()
            .AnyAsync(c => c.Id == category.Id && c.IsDeleted));
    }

    [Fact]
    public async Task Delete_WithActiveTasks_ReturnsConflict()
    {
        using var context = CreateContext();

        var category = new Category { Name = "Development" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.Tasks.Add(new TaskItem
        {
            Title = "Test task",
            CategoryId = category.Id,
            AssignedToUserId = "user-1",
            CreatedByUserId = "user-1"
        });

        await context.SaveChangesAsync();

        var controller = new CategoriesController(context);

        var result = await controller.Delete(category.Id);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Delete_WithNonexistentId_ReturnsNotFound()
    {
        using var context = CreateContext();
        var controller = new CategoriesController(context);

        var result = await controller.Delete(999);

        Assert.IsType<NotFoundResult>(result);
    }
}