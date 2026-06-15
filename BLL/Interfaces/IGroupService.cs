using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IGroupService
    {
        Task<IEnumerable<GroupDTO>> GetAllGroupsAsync();
        Task AddGroupAsync(GroupDTO groupDto);
        Task DeleteGroupAsync(int id);
    }
}