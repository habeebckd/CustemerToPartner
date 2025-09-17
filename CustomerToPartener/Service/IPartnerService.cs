using CustomerToPartener.Dto;
using CustomerToPartener.Model;

namespace CustomerToPartener.Service
{
    public interface IPartnerService
    {
        Task<List<Partner>> GetAllAsync();
        Task<Partner?> GetByIdAsync(int id);
        Task<Partner> CreateAsync(CreateCustomerDto dto); 
        Task<bool> UpdateAsync(int id, UpdateCustomerDto dto);
        Task<bool> DeleteAsync(int id);

        Task<Partner?> MoveToPartnerAsync(int customerId);

    }
}
