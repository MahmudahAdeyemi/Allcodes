using Quran.Models.Entities;

namespace Quran.Interfaces.Repository
{
    public interface IInstructorRepository
    {
        Task AddAsync(Instructor instructor);
        Task DeleteAsync(Instructor instructor);
        Task<List<Instructor>> GetAllAsync();
        Task SaveChangesAsync();
        Task<Instructor> GetByIdAsync(int id);
        Task<Instructor> GetByUserIdAsync(string userId);
    }
}