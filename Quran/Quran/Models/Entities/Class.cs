namespace Quran.Models.Entities
{
    public class Class
    {
        public int Id { get; set; }
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public string UserId { get; set; }
        public MyUser User { get; set; }

        public DateTime ScheduledAt { get; set; }
        public int DurationInMinutes { get; set; }

        public string MeetingLink { get; set; }
        public bool HasHappened { get; set; } = false;
    }
}
