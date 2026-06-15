using System.Collections.Generic;

namespace DAL.Entities
{
    public class Auditorium
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }

        // ДОДАЛИ СЛОВО virtual ОСЬ ТУТ:
        public virtual ICollection<ScheduleItem> ScheduleItems { get; set; } = new List<ScheduleItem>();
    }
}