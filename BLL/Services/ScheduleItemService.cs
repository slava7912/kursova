using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services
{
    public class ScheduleItemService : IScheduleItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ScheduleItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ScheduleItemDTO>> GetAllScheduleItemsAsync()
        {
            // Використовуємо новий метод, щоб дістати розклад разом зі словами (назвами)
            var scheduleItems = await _unitOfWork.ScheduleItemRepository.GetAllWithIncludeAsync(
                s => s.Discipline,
                s => s.Teacher,
                s => s.Group,
                s => s.Auditorium
            );
            
            return _mapper.Map<IEnumerable<ScheduleItemDTO>>(scheduleItems);
        }

        public async Task AddScheduleItemAsync(ScheduleItemDTO scheduleItemDto)
        {
            var scheduleItem = _mapper.Map<ScheduleItem>(scheduleItemDto);
            await _unitOfWork.ScheduleItemRepository.AddAsync(scheduleItem);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteScheduleItemAsync(int id)
        {
            var item = await _unitOfWork.ScheduleItemRepository.GetByIdAsync(id);
            
            if (item != null)
            {
                _unitOfWork.ScheduleItemRepository.Delete(item);
                await _unitOfWork.SaveAsync();
            }
        }
    }
}