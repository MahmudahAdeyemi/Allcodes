using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IInstructorService
    {
        Task<BaseResponse> AddInstructor(AddInstructorRequestModel model);
        Task<InstructorResponseModel> GetAllInstructorsAsync();
        Task<GetInstructorResponseModel> GetInstructorByUserId();
        Task ToggleStatusAsync(int id);
        Task<InstructorResponseModel> GetAllActiveInstructorsAsync();
    }
}