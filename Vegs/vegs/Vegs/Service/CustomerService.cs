using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public CustomerResponse AddUser(CustomerRequestModel customerRequestModel)
        {
          if (customerRequestModel is null)
            {
                throw new ArgumentNullException();
            }
            var customer = new Customer
            {
                FirstName = customerRequestModel.FirstName,
                LastName = customerRequestModel.LastName,
                Email = customerRequestModel.Email,
                Password = customerRequestModel.Password,
                PhoneNumber = customerRequestModel.PhoneNumber
            };

            _customerRepository.AddUser(customer);
            return new CustomerResponse(customer.FullName, customer.Email, customer.PhoneNumber);               
        }

        public CustomerResponse CustomerDetails(CustomerRequestModel customerRequestModel)
        {
            var custommer = _customerRepository.GetUserById(customerRequestModel.Id);
            if(custommer is null)
            {
                throw new ArgumentNullException();
            }
            var _customer = new CustomerResponse(custommer.FullName, custommer.Email, custommer.PhoneNumber);
            return _customer;
        }

        public IEnumerable<CustomerResponse> GetAllCustomer()
        {
            var customer = _customerRepository.Customers();
            if(customer is null)
            {
                throw new ArgumentNullException();
            }
            var _customer = customer.Select(c => new CustomerResponse(c
                .FullName, c.Email, c.PhoneNumber)).ToList();
            return _customer;
        }

        public CustomerResponse UpdateUser(CustomerRequestModel customerRequestModel)
        {
            if (customerRequestModel is null)
            {
                throw new ArgumentNullException();
            }
            var customer = new Customer
            {
                FirstName = customerRequestModel.FirstName,
                LastName = customerRequestModel.LastName,
                Email = customerRequestModel.Email,
                Password = customerRequestModel.Password,
                PhoneNumber = customerRequestModel.PhoneNumber
            };

            _customerRepository.UpdateUser(customer);
            return new CustomerResponse(customer.FullName, customer.Email, customer.PhoneNumber);
        }

       

    }
}
