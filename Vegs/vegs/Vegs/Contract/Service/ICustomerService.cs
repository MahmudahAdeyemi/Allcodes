using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Contract.Service
{
    public interface ICustomerService 
    {
        CustomerResponse AddUser(CustomerRequestModel customerRequestModel);
        CustomerResponse UpdateUser(CustomerRequestModel customerRequestModel);
        CustomerResponse CustomerDetails(CustomerRequestModel customerRequestModel);
        IEnumerable<CustomerResponse> GetAllCustomer();     
        
    }
}
