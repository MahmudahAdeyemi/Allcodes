using Quran.Models.Entities;

namespace Quran.DTOs
{
    public class InstructorDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Bio { get; set; }
        public int ClassesCount { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}
