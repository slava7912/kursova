using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services
{
    public class DisciplineService : IDisciplineService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DisciplineService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DisciplineDTO>> GetAllDisciplinesAsync()
        {
            var disciplines = await _unitOfWork.DisciplineRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DisciplineDTO>>(disciplines);
        }

        public async Task AddDisciplineAsync(DisciplineDTO disciplineDto)
        {
            if (string.IsNullOrWhiteSpace(disciplineDto.Name))
                throw new ValidationException("Назва дисципліни не може бути порожньою.");

            var discipline = _mapper.Map<Discipline>(disciplineDto);
            await _unitOfWork.DisciplineRepository.AddAsync(discipline);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteDisciplineAsync(int id)
        {
            var disciplines = await _unitOfWork.DisciplineRepository.GetAllAsync();
            var disciplineEntity = disciplines.FirstOrDefault(d => d.Id == id);

            if (disciplineEntity != null)
            {
                _unitOfWork.DisciplineRepository.Delete(disciplineEntity);
                await _unitOfWork.SaveAsync();
            }
            else
            {
                throw new Exception("Дисципліну не знайдено в базі.");
            }
        }
    }
}