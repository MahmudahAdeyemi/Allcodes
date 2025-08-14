using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Models.Entities;
using Quran.ResponseModel;
using System.Security.Claims;

namespace Quran.Implementation.Services
{
    public class DiscussionService
    {
        private readonly IDiscussionRepository _discussionRepository;

        private readonly IHttpContextAccessor _httpContextAccessor;
        public DiscussionService(IDiscussionRepository discussionRepository, IHttpContextAccessor httpContextAccessor)
        {
            _discussionRepository = discussionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GetAllDiscussionsResponseModel> GetAllMessagesAsync()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var response = await _discussionRepository.GetAllMessagesAsync();
            return new GetAllDiscussionsResponseModel
            {
                Data = response.Select(m => new DiscussionDTO
                {
                    Id = m.Id,
                    Content = m.Content,
                    UserName = m.User?.UserName,
                    CreatedAt = m.CreatedAt,
                    Likes = m.MessageLikes.Count,
                    AverageRating = m.Ratings.Any() ? m.Ratings.Average(r => r.Score) : 0,
                    IsLikedByCurrentUser = m.MessageLikes.Any(l => l.UserId == userId)
                }).ToList(),
                Message  = "Messages retrieved successfully",
                Status = true
            };
        }
        public async Task<GetAllDiscussionsResponseModel> PostMessageAsync(string content)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var message = new DiscussionMessage
            {
                UserId = userId,
                Content = content
            };
            await _discussionRepository.AddMessageAsync(message);
            return await GetAllMessagesAsync();
        }
        //public async Task<BaseResponse> ToggleLike()
        //{
        //    var user = _httpContextAccessor.HttpContext?.User;
        //    var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        //    await _discussionRepository.GetMessageWithLikesAsync(9);
        //}
    }
}
