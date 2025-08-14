using Microsoft.EntityFrameworkCore;
using Quran.Context;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;
using Quran.ResponseModel;

namespace Quran.Implementation.Repository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly MyContext _context;

        public AdminRepository(MyContext context)
        {
            _context = context;
        }

        public List<MyUser> GetAllUsers()
        {
            return _context.Users.Where(x => x.Role == Role.User).ToList();
        }

        public List<Instructor> GetAllInstructors()
        {
            return _context.Instructors.Include(i => i.User).ToList();
        }

        public List<Class> GetAllLiveClasses()
        {
            return _context.Classes
                .Include(c => c.Instructor).ThenInclude(i => i.User)
                .Include(c => c.User)
                .ToList();
        }

        public async Task<AdminDashboardResponseModel> Dashboard()
        {
            var instructorCount = _context.Instructors.Count();
            var classCount = _context.Classes.Count();
            var userCount = _context.Users.Where(x => x.Role == Role.User).Count();
            return new AdminDashboardResponseModel
            {
                TotalClasses = classCount,
                TotalInstructors = instructorCount,
                TotalUsers = userCount
            };
        }
    }
}
