using Quran.Models.Entities;
using Quran.ResponseModel;

namespace Quran.Interfaces.Repository
{
    public interface IAdminRepository
    {
        Task<AdminDashboardResponseModel> Dashboard();
        List<Instructor> GetAllInstructors();
        List<Class> GetAllLiveClasses();
        List<MyUser> GetAllUsers();
    }
}