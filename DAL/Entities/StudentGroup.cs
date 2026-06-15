using System.Collections.Generic;

namespace DAL.Entities
{
    public class StudentGroup
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Додали магічне слово virtual
        public virtual ICollection<ScheduleItem> ScheduleItems { get; set; } = new List<ScheduleItem>();
    }
}