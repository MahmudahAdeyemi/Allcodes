using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.Models.Entities;
using Vegs.Models.PasswordValidation;
using Vegs.Models.RequestModel;
using Vegs.Repository;

namespace Vegs.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHashers _passwordHasher;
        private readonly ICustomerRepository _customerRepository;
        public UserService(IUserRepository userRepository, IPasswordHashers 
            passwordHasher , ICustomerRepository customerRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _customerRepository = customerRepository;
        }
        public User Login(LoginRequestModel model)
        {

            var user = _userRepository.GetUserByEmail(model.Email);


            //if (user == null || !_passwordHasher.VerifyPassword(user.Password, model.Password))
            //{             

            //    throw new Exception("Invalid credentials.");
            //}


            return user;
        }

        public void SetupAdmin()
        {
            throw new NotImplementedException();
        }

        public void SignIn(SignInRequestModel model)
        {
            // Check if the user already exists by email
            if (_userRepository.GetUserByEmail(model.Email) != null)
            {
                throw new Exception("Email already exists!");
            }

        
            var hashedPassword = _passwordHasher.HashPassword(model.Password);

            
            var user = new User
            {
                
                Email = model.Email,
                Password = hashedPassword,
               
            };

            
            _userRepository.AddUser(user);

           
            var customer = new Customer
            {
                Id = user.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Password = hashedPassword
            };

           
            _customerRepository.AddUser(customer);
        }

    }
}
