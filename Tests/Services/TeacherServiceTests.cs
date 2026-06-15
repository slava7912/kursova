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
    public class TeacherServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Teacher>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly TeacherService _service;

        public TeacherServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockRepository = new Mock<IRepository<Teacher>>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(uow => uow.TeacherRepository).Returns(_mockRepository.Object);
            _service = new TeacherService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllTeachersAsync_ShouldReturnList()
        {
            // Використовуємо реальні поля FirstName та LastName
            var fakeEntities = new List<Teacher> 
            { 
                new Teacher { Id = 1, FirstName = "Олена", LastName = "Шевченко" } 
            };
            var fakeDTOs = new List<TeacherDTO> 
            { 
                new TeacherDTO { Id = 1, FirstName = "Олена", LastName = "Шевченко" } 
            };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);
            _mockMapper.Setup(m => m.Map<IEnumerable<TeacherDTO>>(fakeEntities)).Returns(fakeDTOs);

            var result = await _service.GetAllTeachersAsync();

            Assert.NotNull(result);
            Assert.Single(result);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task AddTeacherAsync_ShouldSave()
        {
            // Використовуємо реальні поля FirstName та LastName
            var dto = new TeacherDTO { FirstName = "Новий", LastName = "Викладач" };
            var entity = new Teacher { FirstName = "Новий", LastName = "Викладач" };

            _mockMapper.Setup(m => m.Map<Teacher>(dto)).Returns(entity);

            await _service.AddTeacherAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(entity), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}