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
    public class AuditoriumsControllerTests
    {
        private readonly Mock<IAuditoriumService> _mockService;
        private readonly AuditoriumsController _controller;

        public AuditoriumsControllerTests()
        {
            _mockService = new Mock<IAuditoriumService>();
            _controller = new AuditoriumsController(_mockService.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOkResult()
        {
            var fakeList = new List<AuditoriumDTO> { new AuditoriumDTO { Id = 1, Name = "101-А" } };
            _mockService.Setup(s => s.GetAllAuditoriumsAsync()).ReturnsAsync(fakeList);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedItems = Assert.IsAssignableFrom<IEnumerable<AuditoriumDTO>>(okResult.Value);
            Assert.Single(returnedItems);
        }
    }
}