namespace BLL.DTOs
{
    public class ScheduleItemDTO
    {
        public int Id { get; set; }
        public int DisciplineId { get; set; }
        public string? DisciplineName { get; set; }
        
        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }
        
        public int GroupId { get; set; }
        public string? GroupName { get; set; }
        
        public int AuditoriumId { get; set; }
        public string? AuditoriumName { get; set; }
        
        public string DayOfWeek { get; set; } = string.Empty;
        public int LessonNumber { get; set; }
        
        // НОВЕ ПОЛЕ: Тип заняття
        public string LessonType { get; set; } = "Лекція";
    }
}