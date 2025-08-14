using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.ResponseModel;

namespace Quran.Implementation.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public AdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<AdminDashboardResponseModel> Dashboard()
        {
            var response = await _adminRepository.Dashboard();
            return response;
        }
        public async Task<InstructorResponseModel> GetAllInstructors()
        {
            var instructors = _adminRepository.GetAllInstructors();
            var dto = instructors.Select(i => new InstructorDTO
            {
                Id = i.Id,
                FullName = i.FullName,
                Bio = i.Bio,
                Email = i.User?.Email,
                IsActive = i.IsActive
            }).ToList();
            return new InstructorResponseModel
            {
                Data = dto,
                Message = "Instructors retrieved successfully",
                Status = true
            };
        }
        public async Task<ClassResponseModel> GetAllLiveClasses()
        {
            var classes = _adminRepository.GetAllLiveClasses();
            var dto = classes.Select(c => new ClassDTO
            {
                Id = c.Id,
                InstructorName = c.Instructor?.FullName,
                InstructorEmail = c.Instructor?.User?.Email,
                StudentEmail = c.User?.Email,
                ScheduledAt = c.ScheduledAt,
                MeetingLink = c.MeetingLink,
                HasHappened = c.HasHappened
            }).ToList();
            return new ClassResponseModel
            {
                Data = dto,
                Message = "Live classes retrieved successfully",
                Status = true
            };
        }
        public async Task<UserResponseModel> GetAllUsers()
        {
            var users = _adminRepository.GetAllUsers();
            var dto = users.Select(u => new UserDTO
            {
                Id = u.Id,
                Email = u.Email,
                Name = u.UserName
            }).ToList();
            return new UserResponseModel
            {
                Data = dto,
                Message = "Users retrieved successfully",
                Status = true
            };
        }
    }
}
