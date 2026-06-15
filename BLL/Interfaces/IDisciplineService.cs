using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IDisciplineService
    {
        Task<IEnumerable<DisciplineDTO>> GetAllDisciplinesAsync();
        Task AddDisciplineAsync(DisciplineDTO disciplineDto);
        Task DeleteDisciplineAsync(int id);
    }
}