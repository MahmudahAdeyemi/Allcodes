using Quran.RequestModel;
using Quran.ResponseModel;

namespace Quran.Interfaces.Services
{
    public interface IChatService
    {
        Task<ChatResponseModel> AskQuestion(ChatRequestModel model);
    }
}