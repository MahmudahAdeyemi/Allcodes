namespace Quran.Models.Entities
{
    public class Instructor
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public MyUser User { get; set; }
        public string Password { get; set; } 
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Class> Classes { get; set; }
    }
}
