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
    public class DisciplineServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Discipline>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly DisciplineService _service;

        public DisciplineServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockRepository = new Mock<IRepository<Discipline>>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(uow => uow.DisciplineRepository).Returns(_mockRepository.Object);
            _service = new DisciplineService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllDisciplinesAsync_ShouldReturnList()
        {
            // Якщо поле називається DisciplineName, а не Name — просто виправ це тут
            var fakeEntities = new List<Discipline> { new Discipline { Id = 1, Name = "Програмування" } };
            var fakeDTOs = new List<DisciplineDTO> { new DisciplineDTO { Id = 1, Name = "Програмування" } };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);
            _mockMapper.Setup(m => m.Map<IEnumerable<DisciplineDTO>>(fakeEntities)).Returns(fakeDTOs);

            var result = await _service.GetAllDisciplinesAsync();

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task AddDisciplineAsync_ShouldSave()
        {
            var dto = new DisciplineDTO { Name = "Бази даних" };
            var entity = new Discipline { Name = "Бази даних" };

            _mockMapper.Setup(m => m.Map<Discipline>(dto)).Returns(entity);

            await _service.AddDisciplineAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(entity), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}