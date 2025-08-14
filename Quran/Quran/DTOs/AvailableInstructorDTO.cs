namespace Quran.DTOs
{
    public class AvailableInstructorDTO
    {
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
        public List<DateTime> AvailableSlots { get; set; }
    }
}
