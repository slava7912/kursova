using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisciplinesController : ControllerBase
    {
        private readonly IDisciplineService _disciplineService;

        public DisciplinesController(IDisciplineService disciplineService)
        {
            _disciplineService = disciplineService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DisciplineDTO>>> GetAll()
        {
            var disciplines = await _disciplineService.GetAllDisciplinesAsync();
            return Ok(disciplines);
        }

        [HttpPost]
        public async Task<ActionResult> Add([FromBody] DisciplineDTO disciplineDto)
        {
            await _disciplineService.AddDisciplineAsync(disciplineDto);
            return Ok("Дисципліну успішно додано.");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _disciplineService.DeleteDisciplineAsync(id);
                return Ok(new { Message = "Дисципліну успішно видалено." });
            }
            catch (Exception ex)
            {
                return BadRequest("Не вдалося видалити: " + ex.Message);
            }
        }
    }
}