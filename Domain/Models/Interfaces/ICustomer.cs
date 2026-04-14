using Domain.Models.DTO;

namespace Domain.Models.Interfaces
{
    public interface ICustomer
    {
        Task<List<CustomerDto>> GetCustomers();
        Task<CustomerDto?> GetCustomerById(string CustomerId);
        Task<CustomerDto?> InsertCustomer(CustomerDto customer);
    }
}
