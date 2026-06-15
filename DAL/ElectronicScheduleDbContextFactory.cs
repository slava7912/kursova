using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL
{
    // Цей клас потрібен тільки для створення міграцій та оновлення бази даних з консолі
    public class ElectronicScheduleDbContextFactory : IDesignTimeDbContextFactory<ElectronicScheduleDbContext>
    {
        public ElectronicScheduleDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ElectronicScheduleDbContext>();
            
            // Вказуємо пряме підключення до нашого локального SQL Server
            optionsBuilder.UseSqlServer("Server=.;Database=ElectronicScheduleDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=true");

            return new ElectronicScheduleDbContext(optionsBuilder.Options);
        }
    }
}