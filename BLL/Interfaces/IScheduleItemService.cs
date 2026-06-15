using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTOs;

namespace BLL.Interfaces
{
    public interface IScheduleItemService
    {
        // Отримати весь розклад
        Task<IEnumerable<ScheduleItemDTO>> GetAllScheduleItemsAsync();
        
        // Додати нову пару
        Task AddScheduleItemAsync(ScheduleItemDTO scheduleItemDto);
        
        // ВИДАЛИТИ пару за її ID
        Task DeleteScheduleItemAsync(int id);
    }
}