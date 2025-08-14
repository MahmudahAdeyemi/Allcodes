using Microsoft.EntityFrameworkCore;
using NETCore.MailKit.Core;
using Quran.Context;
using static System.Net.WebRequestMethods;

namespace Quran.Implementation.Services
{
    public class ReminderService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public ReminderService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<MyContext>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                var now = DateTime.Now;

                var classes = await context.Classes
                    .Include(c => c.User)
                    .Where(c =>
                        !c.HasHappened &&
                        c.ScheduledAt > now &&
                        c.ScheduledAt <= now.AddMinutes(30))
                    .ToListAsync();

                foreach (var cls in classes)
                {
                    string message = $@"
                    📢 Friendly Reminder!

                    Your live class is scheduled to start at {cls.ScheduledAt:hh:mm tt} today.

                    Please be punctual. ⏰
                        
                    ⚠️ If you miss this class, there is NO make-up class available.

                    Click here to join your class: https://localhost:7076/Class/Join/{cls.Id}";

                     await emailService.SendAsync(cls.User.Email, "⏰ Class Reminder", message);

                }
                var startingClasses = await context.Classes
                    .Include(c => c.User)
                    .Where(c => c.ScheduledAt == DateTime.Now)
                    .ToListAsync();
                foreach (var cls in classes)
                {
                    string message = $@"
                    📢 Friendly Reminder!

                    Your live class is scheduled to start at NOW.

                    Please be punctual. ⏰
                        
                    ⚠️ If you miss this class, there is NO make-up class available.

                    Click here to join your class: https://localhost:7076/Class/Join/{cls.Id}";

                    await emailService.SendAsync(cls.User.Email, "⏰ Class Reminder", message);

                }
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }

}
