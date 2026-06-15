using System.Collections.Generic;

namespace DAL.Entities
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Назва групи (напр. "ПІ-4")
        public int CourseYear { get; set; } // Курс (напр. 2)
        
        // Створили нову властивість з virtual для зв'язку
        public virtual ICollection<ScheduleItem> ScheduleItems { get; set; } = new List<ScheduleItem>();
    }
}