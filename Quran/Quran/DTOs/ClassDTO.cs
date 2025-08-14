namespace Quran.DTOs
{
    public class ClassDTO
    {
        public int Id { get; set; }

        public string InstructorName { get; set; }
        public string InstructorEmail { get; set; }

        public string StudentEmail { get; set; }

        public DateTime ScheduledAt { get; set; }

        public string MeetingLink { get; set; }
        public bool HasHappened { get; set; }
    }
}
