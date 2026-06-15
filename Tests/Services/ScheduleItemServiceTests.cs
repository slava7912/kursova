using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions; // ДОДАНО: Для роботи з лямбда-виразами Include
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
    public class ScheduleItemServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<ScheduleItem>> _mockScheduleRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly ScheduleItemService _scheduleService;

        public ScheduleItemServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockScheduleRepository = new Mock<IRepository<ScheduleItem>>();
            _mockMapper = new Mock<IMapper>();

            _mockUnitOfWork.Setup(uow => uow.ScheduleItemRepository).Returns(_mockScheduleRepository.Object);

            _scheduleService = new ScheduleItemService(_mockUnitOfWork.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task GetAllScheduleItemsAsync_ShouldReturnListOfScheduleItemDTOs()
        {
            // Arrange
            var fakeItems = new List<ScheduleItem>
            {
                new ScheduleItem { Id = 1, TeacherId = 1, GroupId = 1, DayOfWeek = "Понеділок" },
                new ScheduleItem { Id = 2, TeacherId = 2, GroupId = 2, DayOfWeek = "Вівторок" }
            };

            var fakeItemDTOs = new List<ScheduleItemDTO>
            {
                new ScheduleItemDTO { Id = 1, TeacherId = 1, TeacherName = "Шевченко Олена", GroupId = 1, GroupName = "ПІ-1", DayOfWeek = "Понеділок" },
                new ScheduleItemDTO { Id = 2, TeacherId = 2, TeacherName = "Малюк Василь", GroupId = 2, GroupName = "ПІ-2", DayOfWeek = "Вівторок" }
            };

            // ВИПРАВЛЕННЯ: Вчимо фейк реагувати саме на GetAllWithIncludeAsync з будь-якими параметрами
            _mockScheduleRepository
                .Setup(r => r.GetAllWithIncludeAsync(It.IsAny<Expression<Func<ScheduleItem, object>>[]>()))
                .ReturnsAsync(fakeItems);
            
            _mockMapper.Setup(m => m.Map<IEnumerable<ScheduleItemDTO>>(It.IsAny<IEnumerable<ScheduleItem>>()))
                       .Returns(fakeItemDTOs);

            // Act
            var result = await _scheduleService.GetAllScheduleItemsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Equal("Шевченко Олена", result.First().TeacherName);
            
            // ВИПРАВЛЕННЯ: Перевіряємо, чи викликався GetAllWithIncludeAsync
            _mockScheduleRepository.Verify(r => r.GetAllWithIncludeAsync(It.IsAny<Expression<Func<ScheduleItem, object>>[]>()), Times.Once);
        }

        [Fact]
        public async Task AddScheduleItemAsync_ShouldCallRepositoryAddAndSaveChanges()
        {
            // Arrange
            var newItemDTO = new ScheduleItemDTO { TeacherId = 3, GroupId = 3, DayOfWeek = "Середа" };
            var newItem = new ScheduleItem { TeacherId = 3, GroupId = 3, DayOfWeek = "Середа" };

            _mockMapper.Setup(m => m.Map<ScheduleItem>(newItemDTO)).Returns(newItem);

            // Act
            await _scheduleService.AddScheduleItemAsync(newItemDTO);

            // Assert
            _mockScheduleRepository.Verify(r => r.AddAsync(newItem), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteScheduleItemAsync_ShouldCallSaveChanges()
        {
            // Arrange
            int itemId = 1;
            var fakeItem = new ScheduleItem { Id = itemId, TeacherId = 4, GroupId = 4 };

            _mockScheduleRepository.Setup(r => r.GetByIdAsync(itemId)).ReturnsAsync(fakeItem);

            // Act
            await _scheduleService.DeleteScheduleItemAsync(itemId);

            // Assert
            _mockScheduleRepository.Verify(r => r.Delete(It.IsAny<ScheduleItem>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}