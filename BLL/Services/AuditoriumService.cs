using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AuditoriumService : IAuditoriumService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Впровадження залежностей (Dependency Injection) через конструктор
        public AuditoriumService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AuditoriumDTO>> GetAllAuditoriumsAsync()
        {
            var auditoriums = await _unitOfWork.AuditoriumRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<AuditoriumDTO>>(auditoriums);
        }

        public async Task<AuditoriumDTO> GetAuditoriumByIdAsync(int id)
        {
            var auditorium = await _unitOfWork.AuditoriumRepository.GetByIdAsync(id);
            if (auditorium == null)
            {
                // Вимога з методички: використання виключень
                throw new ValidationException($"Аудиторію з ID {id} не знайдено.");
            }
            return _mapper.Map<AuditoriumDTO>(auditorium);
        }

        public async Task AddAuditoriumAsync(AuditoriumDTO auditoriumDto)
        {
            if (string.IsNullOrWhiteSpace(auditoriumDto.Name))
            {
                throw new ValidationException("Назва аудиторії не може бути порожньою.");
            }

            var auditorium = _mapper.Map<Auditorium>(auditoriumDto);
            await _unitOfWork.AuditoriumRepository.AddAsync(auditorium);
            await _unitOfWork.SaveAsync(); // Обов'язкове збереження через UnitOfWork
        }

        public async Task UpdateAuditoriumAsync(AuditoriumDTO auditoriumDto)
        {
            var auditorium = _mapper.Map<Auditorium>(auditoriumDto);
            _unitOfWork.AuditoriumRepository.Update(auditorium);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAuditoriumAsync(int id)
        {
            var auditorium = await _unitOfWork.AuditoriumRepository.GetByIdAsync(id);
            if (auditorium == null)
            {
                throw new ValidationException($"Аудиторію з ID {id} не знайдено.");
            }

            _unitOfWork.AuditoriumRepository.Delete(auditorium);
            await _unitOfWork.SaveAsync();
        }
    }
}