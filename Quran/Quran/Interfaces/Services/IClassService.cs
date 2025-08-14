using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IClassService
    {
        Task CheckAndMarkEndedClassesAsync();
        Task<BaseResponse> BookLiveClassAsync(CreateClass model);
        Task<AvailableSlotResponseModel> GetAvailableSlot(GetAvailableSlotRequestModel model);
        Task<ClassResponseModel> GetClassesByUserId();
        Task<JoinClassResponseModel> Join(int id);
    }
}