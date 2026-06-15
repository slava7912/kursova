using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _configuration = configuration;
        }

        public async Task RegisterAsync(UserDTO userDto)
        {
            if (string.IsNullOrWhiteSpace(userDto.Username) || string.IsNullOrWhiteSpace(userDto.Password))
                throw new ValidationException("Логін та пароль не можуть бути порожніми.");

            var allUsers = await _unitOfWork.UserRepository.GetAllAsync();
            if (allUsers.Any(u => u.Username.Equals(userDto.Username, StringComparison.OrdinalIgnoreCase)))
                throw new ValidationException("Користувач з таким логіном вже існує.");

            var user = _mapper.Map<User>(userDto);
            if (string.IsNullOrWhiteSpace(user.Role))
            {
                user.Role = "User";
            }

            await _unitOfWork.UserRepository.AddAsync(user);
            await _unitOfWork.SaveAsync();
        }

        public async Task<UserDTO?> LoginAsync(string username, string password)
        {
            var allUsers = await _unitOfWork.UserRepository.GetAllAsync();
            var user = allUsers.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user == null)
                return null;

            var userDto = _mapper.Map<UserDTO>(user);

            // Створюємо офіційний електронний пропуск (токен) від Microsoft
            userDto.Token = GenerateJwtToken(user);

            return userDto;
        }

        private string GenerateJwtToken(User user)
        {
            var userRole = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;
            var userName = string.IsNullOrWhiteSpace(user.Username) ? "Unknown" : user.Username;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, userRole),
                // ДОДАЄМО ID ГРУПИ В ТОКЕН (якщо воно є, інакше передаємо "0")
                new Claim("GroupId", user.GroupId?.ToString() ?? "0")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ScheduleServer",
                audience: "ScheduleClients",
                claims: claims,
                expires: DateTime.Now.AddHours(2), // Пропуск діє 2 години
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.UserRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }
        
        public async Task ChangePasswordAsync(string username, string newPassword)
        {
            var users = await _unitOfWork.UserRepository.GetAllAsync();
            var userEntity = users.FirstOrDefault(u => u.Username == username);

            if (userEntity != null)
            {
                // Змінюємо пароль
                userEntity.Password = newPassword; 

                // ПРОСТО ЗБЕРІГАЄМО (без виклику Update)
                // Entity Framework сам побачить, що пароль змінився!
                await _unitOfWork.SaveAsync();
            }
            else
            {
                throw new Exception("Користувача не знайдено");
            }
        }

        // ==========================================
        // МЕТОД ДЛЯ ВИДАЛЕННЯ КОРИСТУВАЧА
        // ==========================================
        public async Task DeleteUserAsync(int id)
        {
            var users = await _unitOfWork.UserRepository.GetAllAsync();
            var userEntity = users.FirstOrDefault(u => u.Id == id);

            if (userEntity != null)
            {
                // Видаляємо через репозиторій
                // Примітка: Якщо в твоєму IUserRepository цей метод називається просто Delete(id) або Remove(userEntity) без Async, 
                // просто прибери await і зміни назву методу тут.
                _unitOfWork.UserRepository.Delete(userEntity);
                
                // Зберігаємо зміни в БД
                await _unitOfWork.SaveAsync();
            }
            else
            {
                throw new Exception("Користувача не знайдено в базі.");
            }
        }
    }
}