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
    public class GroupServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<Group>> _mockGroupRepository; // 1. Створили фейк для репозиторію
        private readonly Mock<IMapper> _mockMapper;
        private readonly GroupService _groupService;

        public GroupServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockGroupRepository = new Mock<IRepository<Group>>(); // 2. Ініціалізували його
            _mockMapper = new Mock<IMapper>();

            // 3. МАГІЯ ТУТ: Кажемо UnitOfWork повертати наш фейковий репозиторій замість null
            _mockUnitOfWork.Setup(uow => uow.GroupRepository).Returns(_mockGroupRepository.Object);

            _groupService = new GroupService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllGroupsAsync_ShouldReturnListOfGroupDTOs()
        {
            // Arrange
            var fakeGroups = new List<Group>
            {
                new Group { Id = 1, Name = "ПІ-1" },
                new Group { Id = 2, Name = "ПІ-2" }
            };

            var fakeGroupDTOs = new List<GroupDTO>
            {
                new GroupDTO { Id = 1, Name = "ПІ-1" },
                new GroupDTO { Id = 2, Name = "ПІ-2" }
            };

            // Тепер налаштовуємо саме репозиторій
            _mockGroupRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeGroups);

            _mockMapper.Setup(m => m.Map<IEnumerable<GroupDTO>>(fakeGroups))
                       .Returns(fakeGroupDTOs);

            // Act
            var result = await _groupService.GetAllGroupsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("ПІ-1", result.First().Name);
            
            _mockGroupRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task AddGroupAsync_ShouldCallRepositoryAddAndSaveChanges()
        {
            // Arrange
            var newGroupDTO = new GroupDTO { Name = "Нова Група" };
            var newGroup = new Group { Name = "Нова Група" };

            _mockMapper.Setup(m => m.Map<Group>(newGroupDTO)).Returns(newGroup);

            // Act
            await _groupService.AddGroupAsync(newGroupDTO);

            // Assert
            // Перевіряємо виклик на рівні самого репозиторію
            _mockGroupRepository.Verify(r => r.AddAsync(newGroup), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteGroupAsync_ShouldCallSaveChanges()
        {
            // Arrange
            int groupId = 1;
            var fakeGroup = new Group { Id = groupId, Name = "Точно існуюча група" };
            var fakeGroups = new List<Group> { fakeGroup }; // Пакуємо групу в список

            // Вчимо фейковий репозиторій віддавати список при виклику GetAllAsync()
            _mockGroupRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeGroups);

            // Act
            await _groupService.DeleteGroupAsync(groupId);

            // Assert
            // Перевіряємо, чи сервіс викликав синхронний метод Delete з нашою групою
            _mockGroupRepository.Verify(r => r.Delete(fakeGroup), Times.Once);
            
            // Перевіряємо, чи збереглись зміни
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}