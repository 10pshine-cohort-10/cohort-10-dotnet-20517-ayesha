using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManager.API.Controllers;
using TaskManager.API.DTOs;
using TaskManager.API.Models;

namespace TaskManager.API.Tests.Profile;

public class ProfileControllerTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly ProfileController _controller;

    private const string UserId = "user-123";

    public ProfileControllerTests()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);

        _controller = new ProfileController(_userManagerMock.Object);

        var identity = new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, UserId)
            },
            "TestAuthentication");

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    [Fact]
    public async Task GetMyProfile_ValidUser_ReturnsProfile()
    {
        var user = new ApplicationUser
        {
            Id = UserId,
            FullName = "Ali",
            Email = "ali@test.com",
            IsDeleted = false
        };

        _userManagerMock
            .Setup(x => x.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "User" });

        var result = await _controller.GetMyProfile();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var profile = Assert.IsType<UserProfileResponseDto>(okResult.Value);

        Assert.Equal(UserId, profile.Id);
        Assert.Equal("Ali", profile.FullName);
        Assert.Equal("ali@test.com", profile.Email);
        Assert.Equal("User", profile.Role);
    }

    [Fact]
    public async Task GetMyProfile_UserNotFound_ReturnsUnauthorized()
    {
        _userManagerMock
            .Setup(x => x.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync((ApplicationUser?)null);

        var result = await _controller.GetMyProfile();

        Assert.IsType<UnauthorizedResult>(result.Result);
    }

    [Fact]
    public async Task GetMyProfile_DeletedUser_ReturnsForbid()
    {
        var user = new ApplicationUser
        {
            Id = UserId,
            IsDeleted = true
        };

        _userManagerMock
            .Setup(x => x.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(user);

        var result = await _controller.GetMyProfile();

        Assert.IsType<ForbidResult>(result.Result);

        _userManagerMock.Verify(
            x => x.GetRolesAsync(It.IsAny<ApplicationUser>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMyProfile_UserWithMultipleRoles_ReturnsAllRoles()
    {
        var user = new ApplicationUser
        {
            Id = UserId,
            FullName = "Ali",
            Email = "ali@test.com",
            IsDeleted = false
        };

        _userManagerMock
            .Setup(x => x.GetUserAsync(It.IsAny<ClaimsPrincipal>()))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Admin", "User" });

        var result = await _controller.GetMyProfile();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var profile = Assert.IsType<UserProfileResponseDto>(okResult.Value);

        Assert.Equal("Admin, User", profile.Role);
    }
}