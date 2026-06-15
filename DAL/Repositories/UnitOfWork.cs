using DAL.Entities;
using DAL.Interfaces;

namespace DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ElectronicScheduleDbContext _context;
        private IRepository<Auditorium> _auditoriumRepository;
        private IRepository<Group> _groupRepository;
        private IRepository<Teacher> _teacherRepository;
        private IRepository<Discipline> _disciplineRepository;
        private IRepository<ScheduleItem> _scheduleItemRepository;
        private IRepository<User> _userRepository;

        public UnitOfWork(ElectronicScheduleDbContext context)
        {
            _context = context;
        }

        public IRepository<Auditorium> AuditoriumRepository => 
            _auditoriumRepository ??= new Repository<Auditorium>(_context);

        public IRepository<Group> GroupRepository => 
            _groupRepository ??= new Repository<Group>(_context); // Реалізація для груп
        
        public IRepository<Teacher> TeacherRepository => _teacherRepository ??= new Repository<Teacher>(_context);
        public IRepository<Discipline> DisciplineRepository => 
       _disciplineRepository ??= new Repository<Discipline>(_context);
       public IRepository<ScheduleItem> ScheduleItemRepository => 
    _scheduleItemRepository ??= new Repository<ScheduleItem>(_context);

        public IRepository<User> UserRepository => 
    _userRepository ??= new Repository<User>(_context);

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}