using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PL.Controllers
{
    // [Route] вказує адресу, за якою буде працювати контролер (наприклад, https://localhost:5001/api/auditoriums)
    [Route("api/[controller]")]
    [ApiController]
    public class AuditoriumsController : ControllerBase
    {
        private readonly IAuditoriumService _auditoriumService;

        // Отримуємо сервіс через конструктор (це і є той самий DI з методички)
        public AuditoriumsController(IAuditoriumService auditoriumService)
        {
            _auditoriumService = auditoriumService;
        }

        // GET-запит: отримати всі аудиторії
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditoriumDTO>>> GetAll()
        {
            var auditoriums = await _auditoriumService.GetAllAuditoriumsAsync();
            return Ok(auditoriums); 
        }

        // GET-запит: отримати аудиторію за конкретним ID
        [HttpGet("{id}")]
        public async Task<ActionResult<AuditoriumDTO>> GetById(int id)
        {
            try
            {
                var auditorium = await _auditoriumService.GetAuditoriumByIdAsync(id);
                return Ok(auditorium);
            }
            catch (ValidationException ex)
            {
                // Якщо зловили нашу помилку (наприклад, немає такого ID), повертаємо 400 Bad Request
                return BadRequest(ex.Message); 
            }
        }

        // POST-запит: додати нову аудиторію
        [HttpPost]
        public async Task<IActionResult> Create(AuditoriumDTO auditoriumDto)
        {
            try
            {
                await _auditoriumService.AddAuditoriumAsync(auditoriumDto);
                return Ok("Аудиторію успішно додано.");
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE-запит: видалити аудиторію
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _auditoriumService.DeleteAuditoriumAsync(id);
                return Ok("Аудиторію видалено.");
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}