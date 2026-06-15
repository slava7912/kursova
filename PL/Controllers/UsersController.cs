using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UserDTO userDto)
        {
            await _userService.RegisterAsync(userDto);
            return Ok("Реєстрація успішна.");
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _userService.LoginAsync(request.Username, request.Password);
            if (user == null)
                return BadRequest("Неправильний логін або пароль.");

            return Ok(new { Message = "Вхід успішний.", User = user });
        }

        // ==========================================
        // МЕТОД ДЛЯ СТОРІНКИ "МІЙ ПРОФІЛЬ"
        // ==========================================
        [HttpPost("change-password")]
        public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                await _userService.ChangePasswordAsync(request.Username, request.NewPassword);
                return Ok(new { Message = "Пароль успішно змінено!" });
            }
            catch (Exception ex)
            {
                return BadRequest("Помилка: " + ex.Message);
            }
        }

        // ==========================================
        // МЕТОД ДЛЯ ВИДАЛЕННЯ КОРИСТУВАЧА
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            try
            {
                await _userService.DeleteUserAsync(id);
                return Ok(new { Message = "Користувача успішно видалено." });
            }
            catch (Exception ex)
            {
                return BadRequest("Не вдалося видалити користувача: " + ex.Message);
            }
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // ==========================================
    // DTO ДЛЯ СТОРІНКИ "МІЙ ПРОФІЛЬ"
    // ==========================================
    public class ChangePasswordRequest
    {
        public string Username { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }
}