using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;

namespace Quran.Implementation.Repository
{
    public class ClassRepository : IClassRepository
    {
        private readonly MyContext _context;

        public ClassRepository(MyContext context)
        {
            _context = context;
        }
        public async Task<List<Class>> GetAll()
        => await _context.Classes.Include(c => c.User).Include(c => c.Instructor).ToListAsync();

        public async Task<List<Class>> GetByInstructor(int instructorId)
        => await _context.Classes.Where(c => c.InstructorId == instructorId).ToListAsync();
        public async Task<List<Class>> GetByUser(string userId)
        {
            var classes = await _context.Classes
            .Include(c => c.Instructor)
            .Include(c => c.User)
            .Where(c => c.UserId == userId)
            .ToListAsync();
            return classes;
        }
        public async Task CheckAndMarkEndedClassesAsync()
        {
            var now = DateTime.UtcNow;
            var endedClasses = await _context.Classes
                .Where(c => !c.HasHappened && c.ScheduledAt.AddMinutes(c.DurationInMinutes) <= now)
                .ToListAsync();

            foreach (var c in endedClasses)
            {
                c.HasHappened = true;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<Class> GetById(int id)
        => await _context.Classes.FindAsync(id);
        public async Task<bool> IsTimeSlotTaken(int instructorId, DateTime startTime, int duration)
        {
            var endTime = startTime.AddMinutes(duration);
            return await _context.Classes.AnyAsync(c =>
                c.InstructorId == instructorId &&
                startTime < c.ScheduledAt.AddMinutes(c.DurationInMinutes) &&
                endTime > c.ScheduledAt
            );
        }
        public async Task Add(Class classEntity)
        {
            await _context.Classes.AddAsync(classEntity);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Class>> GetBookedSlots(int instructorId, DateTime date)
        {
            var booked = await _context.Classes
            .Where(c => c.InstructorId == instructorId &&
                        c.ScheduledAt.Date == date.Date)
            .ToListAsync();
            return booked;
            
        }
        public async Task<Class> GetClassById(int id, string userId)
        {
            return _context.Classes.FirstOrDefault(x => x.Id == id && x.UserId == userId);
        }

    }
}
