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
    public class GroupsControllerTests
    {
        private readonly Mock<IGroupService> _mockGroupService;
        private readonly GroupsController _controller;

        public GroupsControllerTests()
        {
            // Імітуємо сервіс бізнес-логіки
            _mockGroupService = new Mock<IGroupService>();
            
            // Передаємо його в контролер
            _controller = new GroupsController(_mockGroupService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResultWithGroups()
        {
            // Arrange
            var fakeGroups = new List<GroupDTO>
            {
                new GroupDTO { Id = 1, Name = "БСТД-F2-24-1-ПІ" },
                new GroupDTO { Id = 2, Name = "ПІ-2" }
            };
            
            _mockGroupService.Setup(s => s.GetAllGroupsAsync()).ReturnsAsync(fakeGroups);

            // Act
            var result = await _controller.GetAll();

            // Assert
            // Перевіряємо, що повернувся статус 200 OK
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            // Перевіряємо, що всередині відповіді лежить наш список груп
            var returnedGroups = Assert.IsAssignableFrom<IEnumerable<GroupDTO>>(okResult.Value);
            
            Assert.Equal(2, returnedGroups.Count());
            Assert.Equal("БСТД-F2-24-1-ПІ", returnedGroups.First().Name);
        }

        [Fact]
        public async Task Add_ShouldReturnOkResult_WhenValidDto()
        {
            // Arrange
            var newGroup = new GroupDTO { Name = "Нова Група" };

            // Act
            var result = await _controller.Add(newGroup);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Групу успішно додано.", okResult.Value);
            
            // Перевіряємо, чи контролер дійсно передав дані в сервіс
            _mockGroupService.Verify(s => s.AddGroupAsync(newGroup), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnOkResult_WhenDeletionIsSuccessful()
        {
            // Arrange
            int groupId = 1;
            // Метод DeleteGroupAsync нічого не повертає (Task), тому просто імітуємо його успішне виконання
            _mockGroupService.Setup(s => s.DeleteGroupAsync(groupId)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(groupId);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockGroupService.Verify(s => s.DeleteGroupAsync(groupId), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldReturnBadRequest_WhenExceptionIsThrown()
        {
            // Arrange
            int groupId = 1;
            string errorMessage = "База даних недоступна";
            
            // Навчаємо фейковий сервіс викидати помилку
            _mockGroupService.Setup(s => s.DeleteGroupAsync(groupId)).ThrowsAsync(new Exception(errorMessage));

            // Act
            var result = await _controller.Delete(groupId);

            // Assert
            // Перевіряємо, що контролер перехопив помилку і повернув статус 400 Bad Request
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal($"Не вдалося видалити: {errorMessage}", badRequestResult.Value);
        }
    }
}