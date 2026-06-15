using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Services;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.Extensions.Configuration; // ДОДАНО для конфігурації
using Moq;
using Xunit;

namespace Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IRepository<User>> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IConfiguration> _mockConfiguration; // ДОДАНО фейк конфігурації
        private readonly UserService _service;

        public UserServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockRepository = new Mock<IRepository<User>>();
            _mockMapper = new Mock<IMapper>();
            _mockConfiguration = new Mock<IConfiguration>();

            // Вчимо конфігурацію віддавати секретний ключ (він має бути довгим для алгоритму HMAC-SHA256)
            _mockConfiguration.Setup(c => c["Jwt:Key"]).Returns("SuperSecretKeyThatIsAtLeast32BytesLong!!");

            _mockUnitOfWork.Setup(uow => uow.UserRepository).Returns(_mockRepository.Object);
            
            // Тепер передаємо ВСІ ТРИ параметри, і червона лінія зникає
            _service = new UserService(_mockUnitOfWork.Object, _mockMapper.Object, _mockConfiguration.Object);
        }

        [Fact]
        public async Task GetAllUsersAsync_ShouldReturnList()
        {
            var fakeEntities = new List<User> { new User { Id = 1, Username = "admin", Role = "Admin" } };
            var fakeDTOs = new List<UserDTO> { new UserDTO { Id = 1, Username = "admin", Role = "Admin" } };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);
            _mockMapper.Setup(m => m.Map<IEnumerable<UserDTO>>(It.IsAny<IEnumerable<User>>())).Returns(fakeDTOs);

            var result = await _service.GetAllUsersAsync();

            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task RegisterAsync_ShouldCallAddAndSave()
        {
            var dto = new UserDTO { Username = "student", Password = "123", Role = "User" };
            var entity = new User { Username = "student", Password = "123", Role = "User" };

            // Повертаємо порожній список, щоб сервіс не викинув помилку "Користувач вже існує"
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>());
            _mockMapper.Setup(m => m.Map<User>(dto)).Returns(entity);

            await _service.RegisterAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(entity), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnUserDtoWithToken_WhenCredentialsAreValid()
        {
            var fakeEntities = new List<User> { new User { Id = 1, Username = "student", Password = "123", Role = "User" } };
            var fakeDTO = new UserDTO { Id = 1, Username = "student", Role = "User" };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);
            _mockMapper.Setup(m => m.Map<UserDTO>(It.IsAny<User>())).Returns(fakeDTO);

            var result = await _service.LoginAsync("student", "123");

            Assert.NotNull(result);
            Assert.NotNull(result.Token); // Перевіряємо, чи успішно згенерувався JWT токен
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldCallSave()
        {
            var fakeEntities = new List<User> { new User { Id = 1, Username = "student", Password = "old_password" } };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeEntities);

            await _service.ChangePasswordAsync("student", "new_password");

            // Перевіряємо, чи змінився пароль і зберігся в БД
            Assert.Equal("new_password", fakeEntities[0].Password);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteUserAsync_ShouldDeleteAndSave()
        {
            int id = 1;
            var fakeEntity = new User { Id = id, Username = "user_to_delete" };
            var fakeList = new List<User> { fakeEntity };

            // Твій UserService використовує GetAllAsync() та FirstOrDefault() для пошуку перед видаленням
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(fakeList);

            await _service.DeleteUserAsync(id);

            _mockRepository.Verify(r => r.Delete(It.IsAny<User>()), Times.Once);
            _mockUnitOfWork.Verify(uow => uow.SaveAsync(), Times.Once);
        }
    }
}