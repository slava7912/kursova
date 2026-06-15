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
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroupDTO>>> GetAll()
        {
            var groups = await _groupService.GetAllGroupsAsync();
            return Ok(groups);
        }

        [HttpPost]
        public async Task<ActionResult> Add([FromBody] GroupDTO groupDto)
        {
            await _groupService.AddGroupAsync(groupDto);
            return Ok("Групу успішно додано.");
        }

        // МЕТОД МАЄ БУТИ ТУТ - ВСЕРЕДИНІ КЛАСУ
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _groupService.DeleteGroupAsync(id);
                return Ok(new { Message = "Групу успішно видалено." });
            }
            catch (Exception ex)
            {
                return BadRequest("Не вдалося видалити: " + ex.Message);
            }
        }
    }
}