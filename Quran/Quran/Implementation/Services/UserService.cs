using Microsoft.AspNetCore.Identity;
using Quran.Interfaces.Repository;
using Quran.Interfaces.Services;
using Quran.Models.Entities;
using Quran.RequestModel;
using Quran.ResponseModel;
using System.Security.Cryptography;
using System.Text;

namespace Quran.Implementation.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly SignInManager<MyUser> _signInManager;
        private readonly UserManager<MyUser> _userManager;

        public UserService(IUserRepository userRepository, SignInManager<MyUser> signInManager, UserManager<MyUser> userManager)
        {
            _userRepository = userRepository;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<MyUser> GetUserByIdAsync(string id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }
        public async Task<MyUser> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }
        public async Task<BaseResponse> LogOut()
        {
            await _signInManager.SignOutAsync();
            return new BaseResponse()
            {
                Message = "Sucessfully logged out",
                Status = true
            };
        }
        
        
        public async Task<BaseResponse> RegisterUserAsync(AddUserRequestModel model)
        {
            var check = await _userRepository.GetUserByEmailAsync(model.Email);

            if (check != null)
            {
                return new BaseResponse()
                {
                    Message = "Email already exist",
                    Status = false
                };
            }

            var user = new MyUser
            {
                Id = Guid.NewGuid().ToString(),
                UserName = model.Name,
                Email = model.Email,
                PasswordHash = HashPassword(model.Password),
                IsLoggedIn = true
            };
            await _userRepository.AddUserAsync(user);
            await _userManager.AddToRoleAsync(user, "User");
            return new BaseResponse()
            {
                Message = "Sucessfuly registered",
                Status = true
            };
        }
        public async Task<LoginResponseModel> LoginUser(LoginRequestModel model)
        {
            var user = await _userRepository.GetUserByEmailAsync(model.Email);
            if (user == null)
            {
                return new LoginResponseModel
                {
                    Message = "User not found",
                    Status = false
                };
            }
            if (user.PasswordHash != HashPassword(model.Password))
            {
                return new LoginResponseModel
                {
                    Message = "Invalid password",
                    Status = false
                };
            }
            await _signInManager.SignInAsync(user, isPersistent: false);
            user.IsLoggedIn = true;
            await _userRepository.UpdateUserAsync(user);
            return new LoginResponseModel
            {
                Role = user.Role,
                Message = "Login successful",
                Status = true
            };
        }
        

        public static string HashPassword(string plainText)
        {
            var hashedPaswordBytes = SHA512.HashData(Encoding.UTF8.GetBytes(plainText));

            StringBuilder builder = new();
            foreach (var b in hashedPaswordBytes)
            {
                builder.Append(b.ToString("x2"));
            }

            return builder.ToString();
        }
        //public async Task UpdateUserAsync(string id, AddUserRequestModel model)
        //{
        //    var user = await _userRepository.GetUserByIdAsync(id);
        //    user = new User
        //    {
        //        Id = id.ToString(),
        //        UserName = model.Name,
        //        Email = model.Email,
        //        PasswordHash = HashPassword(model.Password)
        //    };
        //    await _userRepository.UpdateUserAsync(user);
        //}
        public async Task<BaseResponse> ChangePassword(ChangePasswordRequestModel model)
        {
            var user = await _userRepository.GetUserByEmailAsync(model.Email);
            if (user == null)
            {
                return new BaseResponse()
                {
                    Message = "User not found",
                    Status = false
                };
            }
            user.PasswordHash = HashPassword(model.NewPassword);
            await _userRepository.UpdateUserAsync(user);
            return new BaseResponse()
            {
                Message = "Password changed successfully",
                Status = true
            };
        }

        
    }
}
