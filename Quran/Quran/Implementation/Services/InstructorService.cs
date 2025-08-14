using Microsoft.AspNetCore.Identity;
using Quran.DTOs;
using Quran.Implementation.Repository;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Security.Claims;

namespace Quran.Implementation.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<MyUser> _userManager;

        public InstructorService(IInstructorRepository instructorRepository, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository, UserManager<MyUser> userManager)
        {
            _instructorRepository = instructorRepository;
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _userManager = userManager;
        }
        public async Task<BaseResponse> AddInstructor(AddInstructorRequestModel model)
        {
            var check = await _userRepository.GetUserByEmailAsync(model.Email);

            if (check != null)
            {
                return new BaseResponse()
                {
                    Message = "Email already exist",
                    Status = false
                };
            }
            var user = new MyUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = model.FullName,
                Email = model.Email,
                PasswordHash = UserService.HashPassword(model.Password),
                Role = Role.Instructor,
                IsLoggedIn = true
            };
            await _userManager.AddToRoleAsync(user, "Instructor");
            await _userRepository.AddUserAsync(user);
            var instructor = new Instructor
            {
                Password = UserService.HashPassword(model.Password),
                Email = model.Email,
                UserId = user.Id,
                FullName = model.FullName,
                Bio = model.Bio
            };

            await _instructorRepository.AddAsync(instructor);

            return new BaseResponse
            {
                Message = "Instructor added successfully",
                Status = true
            };
        }
        public async Task<InstructorResponseModel> GetAllInstructorsAsync()
        {
            var instructors = await _instructorRepository.GetAllAsync();
            return new InstructorResponseModel
            {
                Data = instructors.Select(i => new InstructorDTO
                {
                    Id = i.Id,
                    FullName = i.FullName,
                    Email = i.User.Email,
                    ClassesCount = i.Classes.Count,
                    Bio = i.Bio,
                    IsActive = i.IsActive
                }).ToList(),
                Message = "Instructors retrieved successfully",
                Status = true
            };
        }
        public async Task<InstructorResponseModel> GetAllActiveInstructorsAsync()
        {
            var instructors = await _instructorRepository.GetAllAsync();
            var activeInstructors = instructors.Where(i => i.IsActive).ToList();    
            return new InstructorResponseModel
            {
                Data = activeInstructors.Select(i => new InstructorDTO
                {
                    Id = i.Id,
                    FullName = i.FullName,
                    Email = i.User.Email,
                    ClassesCount = i.Classes.Count,
                    Bio = i.Bio,
                    IsActive = i.IsActive
                }).ToList(),
                Message = "Instructors retrieved successfully",
                Status = true
            };
        }
        public async Task<GetInstructorResponseModel> GetInstructorByUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var instructor = await _instructorRepository.GetByUserIdAsync(userId);
            if (instructor == null)
            {
                return new GetInstructorResponseModel
                {
                    Message = "Instructor not found",
                    Status = false
                };
            }
            return new GetInstructorResponseModel
            {
                Data = new InstructorDTO
                {
                    Id = instructor.Id,
                    FullName = instructor.FullName,
                    Email = instructor.User.Email,
                    ClassesCount = instructor.Classes.Count,
                    Bio = instructor.Bio,
                    IsActive = instructor.IsActive
                },
                Classes = instructor.Classes.ToList(),
                Message = "Instructor retrieved successfully",
                Status = true
            };
        }
        public async Task ToggleStatusAsync(int id)
        {
            var instructor = await _instructorRepository.GetByIdAsync(id);
            if (instructor != null)
            {
                instructor.IsActive = !instructor.IsActive;
                await _instructorRepository.SaveChangesAsync();
            }
        }
    }
}
