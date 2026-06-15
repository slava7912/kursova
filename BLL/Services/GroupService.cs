using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GroupService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<GroupDTO>> GetAllGroupsAsync()
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<GroupDTO>>(groups);
        }

        public async Task AddGroupAsync(GroupDTO groupDto)
        {
            if (string.IsNullOrWhiteSpace(groupDto.Name))
                throw new ValidationException("Назва групи не може бути порожньою.");

            var group = _mapper.Map<Group>(groupDto);
            await _unitOfWork.GroupRepository.AddAsync(group);
            await _unitOfWork.SaveAsync();
        }

        // ==========================================
        // МЕТОД ДЛЯ ВИДАЛЕННЯ ГРУПИ
        // ==========================================
        public async Task DeleteGroupAsync(int id)
        {
            var groups = await _unitOfWork.GroupRepository.GetAllAsync();
            var groupEntity = groups.FirstOrDefault(g => g.Id == id);

            if (groupEntity != null)
            {
                // Видаляємо саму сутність через репозиторій
                _unitOfWork.GroupRepository.Delete(groupEntity);
                
                // Зберігаємо зміни
                await _unitOfWork.SaveAsync();
            }
            else
            {
                throw new Exception("Групу не знайдено в базі.");
            }
        }
    }
}