namespace gymapi.Models.DTOs
{
    public class UpdateLessonDto
    {
        public string Name { get; set; } = null!;
        public string Trainer { get; set; } = null!;
        public int DurationMinutes { get; set; }
        public string Level { get; set; } = null!;
    }
}
