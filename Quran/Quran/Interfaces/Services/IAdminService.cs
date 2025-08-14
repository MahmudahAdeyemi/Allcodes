using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IAdminService
    {
        Task<AdminDashboardResponseModel> Dashboard();
        Task<InstructorResponseModel> GetAllInstructors();
        Task<ClassResponseModel> GetAllLiveClasses();
        Task<UserResponseModel> GetAllUsers();
    }
}