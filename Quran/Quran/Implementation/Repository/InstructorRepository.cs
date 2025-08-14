using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly MyContext _context;
        public InstructorRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<List<Instructor>> GetAllAsync()
        {
            return await _context.Instructors.Include(i => i.User).Include(i => i.Classes).ToListAsync();
        }
        public async Task<Instructor> GetByIdAsync(int id)
        {
            return await _context.Instructors.Include(i => i.Classes).FirstOrDefaultAsync(i => i.Id == id);
        }
        public async Task<Instructor> GetByUserIdAsync(string userId)
        {
            return await _context.Instructors
                .Include(i => i.User)
                .Include(i => i.Classes)
                    .ThenInclude(c => c.User) 
                .FirstOrDefaultAsync(i => i.UserId == userId);
        }
        public async Task AddAsync(Instructor instructor)
        {
            await _context.Instructors.AddAsync(instructor);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Instructor instructor)
        {
            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
