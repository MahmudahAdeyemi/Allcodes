using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IClassRepository
    {
        Task Add(Class classEntity);
        Task CheckAndMarkEndedClassesAsync();
        Task<List<Class>> GetAll();
        Task<Class> GetById(int id);
        Task<List<Class>> GetByInstructor(int instructorId);
        Task<List<Class>> GetByUser(string userId);
        Task<bool> IsTimeSlotTaken(int instructorId, DateTime startTime, int duration);
        Task<List<Class>> GetBookedSlots(int instructorId, DateTime date);
        Task<Class> GetClassById(int id, string userId);
    }
}