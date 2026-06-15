using BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IAuditoriumService
    {
        Task<IEnumerable<AuditoriumDTO>> GetAllAuditoriumsAsync();
        Task<AuditoriumDTO> GetAuditoriumByIdAsync(int id);
        Task AddAuditoriumAsync(AuditoriumDTO auditoriumDto);
        Task UpdateAuditoriumAsync(AuditoriumDTO auditoriumDto);
        Task DeleteAuditoriumAsync(int id);
    }
}