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
    public class TeachersControllerTests
    {
        private readonly Mock<ITeacherService> _mockService;
        private readonly TeachersController _controller;

        public TeachersControllerTests()
        {
            _mockService = new Mock<ITeacherService>();
            _controller = new TeachersController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResult()
        {
            var fakeList = new List<TeacherDTO> { new TeacherDTO { Id = 1, FirstName = "Олена", LastName = "Шевченко" } };
            _mockService.Setup(s => s.GetAllTeachersAsync()).ReturnsAsync(fakeList);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedItems = Assert.IsAssignableFrom<IEnumerable<TeacherDTO>>(okResult.Value);
            Assert.Single(returnedItems);
        }
    }
}