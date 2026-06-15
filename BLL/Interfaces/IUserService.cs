using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task RegisterAsync(UserDTO userDto);
        Task<UserDTO> LoginAsync(string username, string password);
        Task ChangePasswordAsync(string username, string newPassword);
        
        // ДОДАЙ ОСЬ ЦЕЙ РЯДОК:
        Task DeleteUserAsync(int id); 
    }
}