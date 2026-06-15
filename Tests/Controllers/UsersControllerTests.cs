using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PL.Controllers;
using Xunit;

namespace Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            _mockUserService = new Mock<IUserService>();
            _controller = new UsersController(_mockUserService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResultWithUsers()
        {
            // Arrange
            var fakeUsers = new List<UserDTO>
            {
                new UserDTO { Id = 1, Username = "admin", Role = "Admin" },
                new UserDTO { Id = 2, Username = "student", Role = "User" }
            };
            _mockUserService.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(fakeUsers);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUsers = Assert.IsAssignableFrom<IEnumerable<UserDTO>>(okResult.Value);
            Assert.Equal(2, returnedUsers.Count());
        }

        [Fact]
        public async Task Register_ShouldReturnOkResult_OnSuccess()
        {
            // Arrange
            var newUser = new UserDTO { Username = "newuser", Password = "123" };

            // Act
            var result = await _controller.Register(newUser);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Реєстрація успішна.", okResult.Value);
            _mockUserService.Verify(s => s.RegisterAsync(newUser), Times.Once);
        }

        [Fact]
        public async Task Login_ShouldReturnOkResult_WhenCredentialsAreValid()
        {
            // Arrange
            var request = new LoginRequest { Username = "student", Password = "123" };
            var fakeUser = new UserDTO { Id = 1, Username = "student", Token = "fake-jwt-token" };
            
            _mockUserService.Setup(s => s.LoginAsync(request.Username, request.Password)).ReturnsAsync(fakeUser);

            // Act
            var result = await _controller.Login(request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task Login_ShouldReturnBadRequest_WhenCredentialsAreInvalid()
        {
            // Arrange
            var request = new LoginRequest { Username = "wrong", Password = "wrong" };
            
            // Імітуємо повернення null, коли логін або пароль неправильні
            _mockUserService.Setup(s => s.LoginAsync(request.Username, request.Password)).ReturnsAsync((UserDTO?)null);

            // Act
            var result = await _controller.Login(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Неправильний логін або пароль.", badRequestResult.Value);
        }

        [Fact]
        public async Task ChangePassword_ShouldReturnOkResult_OnSuccess()
        {
            // Arrange
            var request = new ChangePasswordRequest { Username = "student", NewPassword = "new_password" };
            _mockUserService.Setup(s => s.ChangePasswordAsync(request.Username, request.NewPassword)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.ChangePassword(request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockUserService.Verify(s => s.ChangePasswordAsync(request.Username, request.NewPassword), Times.Once);
        }

        [Fact]
        public async Task ChangePassword_ShouldReturnBadRequest_OnException()
        {
            // Arrange
            var request = new ChangePasswordRequest { Username = "student", NewPassword = "new_password" };
            _mockUserService.Setup(s => s.ChangePasswordAsync(request.Username, request.NewPassword))
                            .ThrowsAsync(new Exception("Користувача не знайдено"));

            // Act
            var result = await _controller.ChangePassword(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Помилка: Користувача не знайдено", badRequestResult.Value?.ToString());
        }

        [Fact]
        public async Task DeleteUser_ShouldReturnOkResult_OnSuccess()
        {
            // Arrange
            int userId = 1;
            _mockUserService.Setup(s => s.DeleteUserAsync(userId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteUser(userId);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockUserService.Verify(s => s.DeleteUserAsync(userId), Times.Once);
        }

        [Fact]
        public async Task DeleteUser_ShouldReturnBadRequest_OnException()
        {
            // Arrange
            int userId = 99; // Неіснуючий ID
            _mockUserService.Setup(s => s.DeleteUserAsync(userId)).ThrowsAsync(new Exception("Не знайдено"));

            // Act
            var result = await _controller.DeleteUser(userId);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Не вдалося видалити користувача: Не знайдено", badRequestResult.Value?.ToString());
        }
    }
}