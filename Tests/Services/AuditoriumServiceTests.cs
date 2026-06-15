using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Services;
using DAL.Entities;
using DAL.Interfaces;
using Moq;
using Xunit;

namespace Tests.Services
{
    public class AuditoriumServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Auditorium>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly AuditoriumService _service;

        public AuditoriumServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockRepository = new Mock<IRepository<Auditorium>>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(uow => uow.AuditoriumRepository).Returns(_mockRepository.Object);
            _service = new AuditoriumService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllAuditoriumsAsync_ShouldReturnList()
        {
            var fakeEntities = new List<Auditorium> { new Auditorium { Id = 1, Name = "101-А" } };
            var fakeDTOs = new List<AuditoriumDTO> { new AuditoriumDTO { Id = 1, Name = "101-А" } };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);
            _mockMapper.Setup(m => m.Map<IEnumerable<AuditoriumDTO>>(fakeEntities)).Returns(fakeDTOs);

            var result = await _service.GetAllAuditoriumsAsync();

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task AddAuditoriumAsync_ShouldSave()
        {
            var dto = new AuditoriumDTO { Name = "202-Б" };
            var entity = new Auditorium { Name = "202-Б" };

            _mockMapper.Setup(m => m.Map<Auditorium>(dto)).Returns(entity);

            await _service.AddAuditoriumAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(entity), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}