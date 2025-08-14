using Markdig;
using Microsoft.Extensions.Options;
using Nest;
using Newtonsoft.Json;
using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Net.Http.Headers;
using System.Runtime;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Quran.Implementation.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;
        private readonly IHistoryRepository _historyRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly OpenAI _openAI;
        private readonly IConfiguration _configuration;

        public ChatService(IChatRepository chatRepository, IHistoryRepository historyRepository, IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, IOptions<OpenAI> openAI, IConfiguration configuration)
        {
            _chatRepository = chatRepository;
            _historyRepository = historyRepository;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _openAI = openAI.Value;
            _configuration = configuration;
        }
        public async Task<ChatResponseModel> AskQuestion(ChatRequestModel model)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var messagesList = await _chatRepository.GetMessagesByUserIdAsync(userId);
            if (messagesList == null && model == null)
            {
                return new ChatResponseModel
                {
                    Message = "No messages found for this user.",
                    Status = false
                };
            }
            if (model == null || string.IsNullOrWhiteSpace(model.Question))
            {
                
                return new ChatResponseModel
                {
                    Data = messagesList.Select(m => new ChatDTO
                    {
                        SentAt = m.SentAt,
                        Content = m.Content,
                        Role = m.Role
                    }).ToList(),
                    Message = "Sucesfully returned",
                    Status = true
                };
            }
            
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _openAI.SecretKey);
            var session = await _chatRepository.GetSessionByUserIdAsync(userId);
            var messages = new List<OpenAiMessage>();
            var searcHistory = await _historyRepository.GetAllHistory(userId);
            if (session == null)
            {
                
                messages.Add(new OpenAiMessage
                {
                    Role = "system",
                    Content = $"You are a trained personal Islamic teacher for pepole with over 50 years of experience, you teach people about Islam from the teachings of the Quran and you are very foraml and very very friendly to all, you do not provide teachings unless you qoute specific parts of the quran where Allah as talked about the time with detailed explanations, illustrations and examples."

                });
                if (searcHistory != null)
                {
                    foreach (var item in searcHistory)
                    {
                        var resultList = System.Text.Json.JsonSerializer.Deserialize<List<SearchDTO>>(item.ResultJson);
                        messages.Add(new OpenAiMessage
                        {
                            Role = "system",
                            Content = $"The user had made research on {item.Query} and this was the response given :{resultList}"
                        });
                    }
                    

                }
                if (session == null)
                {
                    session = new ChatSession
                    {
                        UserId = userId,
                        ResponseId = ""
                    };
                    await _chatRepository.AddSessionAsync(session);
                }


            }
            
            messages.Add(new OpenAiMessage
            {
                Role = "user",
                Content = model.Question
            });
            string json;
            if (session.ResponseId != string.Empty)
            {
                var body = new OpenAiContinuationRequest
                {
                    Model = "gpt-4.1",
                    PreviousResponseId = session.ResponseId,
                    Input = messages
                };
                json = JsonConvert.SerializeObject(body);
            }
            else
            {
                OpenAiRequest body = new OpenAiRequest
                {
                    Model = "gpt-4.1",
                    Input = messages
                };
                json = JsonConvert.SerializeObject(body);
            }
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.openai.com/v1/responses", content);
            if (!response.IsSuccessStatusCode)
            {
                return new ChatResponseModel
                {
                    Message = "Response not gotten",
                    Status = false
                };
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            var aiResponse = JsonConvert.DeserializeObject<OpenAiResponse>(responseContent);
            session.ResponseId = aiResponse.Id;
            await _chatRepository.UpdateResponseIdAsync(session.Id, aiResponse.Id);
            var userMessage = new ChatMessage
            {
                SentAt = DateTime.UtcNow,
                ChatSessionId = session.Id,
                Content = model.Question,
                Role = "user"
            };
            await _chatRepository.AddMessageAsync(userMessage);
            var aiMessage = new ChatMessage
            {
                SentAt = DateTime.UtcNow,
                ChatSessionId = session.Id,
                Content = aiResponse.Output[0].Content[0].Text,
                Role = "assistant"
            };
            await _chatRepository.AddMessageAsync(aiMessage);
            messagesList = await _chatRepository.GetMessagesByUserIdAsync(userId);
            //session.ResponseId = aiResponse.Id;
            //await _chatRepository.UpdateResponseIdAsync(session.Id, aiResponse.Id);
            var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();

            return new ChatResponseModel
            {
                Data = messagesList.Select(m => new ChatDTO
                {
                    SentAt = m.SentAt,
                    Content = Markdown.ToHtml(m.Content, pipeline),
                    Role = m.Role
                }).ToList(),
                Message = Markdown.ToHtml(aiResponse.Output[0].Content[0].Text),
                Status = true
            };

        }
    }
}
