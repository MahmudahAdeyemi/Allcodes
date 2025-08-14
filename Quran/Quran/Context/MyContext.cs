using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Quran.Implementation.Services;
using Quran.Interfaces.Services;
using Quran.Models.Entities;

namespace Quran.Context
{
    public class MyContext : IdentityDbContext<MyUser>
    {
        public MyContext(DbContextOptions<MyContext> options ) : base(options)
        { 
        }
        public DbSet<MyUser> MyUsers { get; set; }
        public DbSet<BookmarkedVerses> BookmarkedVerses { get; set; }
        public DbSet<ReadingPlans> ReadingPlans { get; set; }
        public DbSet<DiscussionMessage> DiscussionMessages { get; set; }
        public DbSet<UserRating> UserRatings { get; set; }
        public DbSet<MessageLike> MessageLikes { get; set; }
        public DbSet<SearchHistory> SearchHistories { get; set; }
        public DbSet<ReadingPlanDay> ReadingPlanDays { get; set; }
        public DbSet<ReadPlan> ReadPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<ChatSession> ChatSessions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var adminRoleId = Guid.NewGuid().ToString();
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Admin"
                },
                new IdentityRole
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Instructor"
                },
                new IdentityRole
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "User"
                }
            );
            var adminUser = new MyUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = "Admin",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                EmailConfirmed = true,
                Role = Role.Admin,
                PasswordHash = UserService.HashPassword("admin")
            };

            builder.Entity<MyUser>().HasData(adminUser);

            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = adminRoleId,
                UserId = adminUser.Id
            });
        }

    }
}
