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
    public class DisciplinesControllerTests
    {
        private readonly Mock<IDisciplineService> _mockService;
        private readonly DisciplinesController _controller;

        public DisciplinesControllerTests()
        {
            _mockService = new Mock<IDisciplineService>();
            _controller = new DisciplinesController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResult()
        {
            var fakeList = new List<DisciplineDTO> { new DisciplineDTO { Id = 1, Name = "Програмування" } };
            _mockService.Setup(s => s.GetAllDisciplinesAsync()).ReturnsAsync(fakeList);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedItems = Assert.IsAssignableFrom<IEnumerable<DisciplineDTO>>(okResult.Value);
            Assert.Single(returnedItems);
        }
    }
}