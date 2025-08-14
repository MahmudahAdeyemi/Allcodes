using Nest;
using Quran.DTOs;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Quran.Implementation.Services
{
    public class ClassService : IClassService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IClassRepository _classRepository;

        public ClassService(IHttpContextAccessor httpContextAccessor, IClassRepository classRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _classRepository = classRepository;
        }

        public async Task<BaseResponse> BookLiveClassAsync(CreateClass model)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var booked = await _classRepository.GetBookedSlots(model.InstructorId,model.ScheduledAt);
            var start = model.ScheduledAt;
            var hasConflict = booked.Any(c =>
            start < c.ScheduledAt.AddMinutes(c.DurationInMinutes) &&
            start.AddMinutes(30) > c.ScheduledAt);
            if (hasConflict)
            {
                return new BaseResponse
                {
                    Message = "Class was not created",
                    Status = false
                };
            }
            var newClass = new Class
            {
                InstructorId = model.InstructorId,
                UserId = userId,
                ScheduledAt = model.ScheduledAt,
                DurationInMinutes = 30,
                MeetingLink = $"https://meet.jit.si/QuranLive_{Guid.NewGuid().ToString().Substring(0, 6)}",
                HasHappened = false
            };

            await _classRepository.Add(newClass);
            return new BaseResponse
            {
                Message = "Class has been sucessfully created",
                Status = true
            };
        }
        public async Task<AvailableSlotResponseModel> GetAvailableSlot(GetAvailableSlotRequestModel model)
        {
            var bookedclasses = await _classRepository.GetBookedSlots(model.InstructorId, model.Date);
            var slots = new List<AvailableSlotsDTO>();

            var startTime = model.Date.Date.AddHours(8);
            var endTime = model.Date.Date.AddHours(17);  

            while (startTime < endTime)
            {
                var end = startTime.AddMinutes(30);
                slots.Add(new AvailableSlotsDTO
                {
                    Start = startTime,
                    End = startTime.AddMinutes(30),
                });
                startTime = end;
            }
            var available = slots
            .Where(slot =>
                !bookedclasses.Any(c =>
                    slot.Start < c.ScheduledAt.AddMinutes(c.DurationInMinutes) &&
                    slot.End > c.ScheduledAt) && slot.Start > DateTime.Now)
            .ToList();
            return new AvailableSlotResponseModel
            {
                Data = available,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        public async Task CheckAndMarkEndedClassesAsync()
        {
            await _classRepository.CheckAndMarkEndedClassesAsync();
        }
        public async Task<ClassResponseModel> GetClassesByUserId ()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var classes = await _classRepository.GetByUser(userId);
            if (classes == null)
            {
                return new ClassResponseModel
                {
                    Data = new List<ClassDTO>(),
                    Message = "No classes found for this user",
                    Status = false
                };
            }
            var classDtos = classes.Select(x => new ClassDTO
            {
                Id = x.Id,
                InstructorName = x.Instructor.FullName,
                InstructorEmail = x.Instructor.Email,
                StudentEmail = x.User.Email,
                ScheduledAt = x.ScheduledAt,
                MeetingLink = x.MeetingLink,
                HasHappened = x.HasHappened
            }).ToList();
            return new ClassResponseModel
            {
                Data = classDtos,
                Message = "Sucessfully returned",
                Status = true
            };
        }
        public async Task<JoinClassResponseModel> Join(int id)
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            var newclass = await _classRepository.GetClassById(id,userId);
            if (newclass == null )
            {
                return new JoinClassResponseModel
                {
                    Message = "No class forund",
                    Status = false
                };
            }

            if (DateTime.Now > newclass.ScheduledAt.AddMinutes(30))
            {
                return new JoinClassResponseModel
                {
                    Message = "Meeting has ended",
                    Status = false
                };

            }
            return new JoinClassResponseModel
            {
                MeetingLink = newclass.MeetingLink,
                StartTime = newclass.ScheduledAt,
                EndTime = newclass.ScheduledAt.AddMinutes(30),
                Status = true,
                Message = "You can join"
            };


        }
    }
}
