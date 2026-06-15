using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Auditorium> AuditoriumRepository { get; }
        IRepository<Group> GroupRepository { get; } // Додали доступ до груп
        IRepository<Teacher> TeacherRepository { get; }
        IRepository<Discipline> DisciplineRepository { get; }
        IRepository<ScheduleItem> ScheduleItemRepository { get; }
        IRepository<User> UserRepository { get; }
        Task SaveAsync();
    }
}