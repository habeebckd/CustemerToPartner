using CustomerToPartener.Data;
using CustomerToPartener.Dto;
using CustomerToPartener.Model;
using Microsoft.EntityFrameworkCore;

namespace CustomerToPartener.Service
{
    public class PartnerService : IPartnerService
    {
        private readonly AppDbContext _context;
        public PartnerService(AppDbContext context) => _context = context;



        public async Task<List<Partner>> GetAllAsync()
        {
            return await _context.Partners.AsNoTracking().ToListAsync();
        }

        public async Task<Partner?> GetByIdAsync(int id)
        {
            return await _context.Partners.FindAsync(id);
        }

        public async Task<Partner> CreateAsync(CreateCustomerDto dto)
        {
            var partner = new Partner
            {
                Name = dto.Name,
                Email = dto.Email,

            };

            _context.Partners.Add(partner);
            await _context.SaveChangesAsync();
            return partner;
        }

        public async Task<bool> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var existing = await _context.Partners.FindAsync(id);
            if (existing == null) return false;

            existing.Name = dto.Name;
            existing.Email = dto.Email;


            _context.Partners.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Partners.FindAsync(id);
            if (existing == null) return false;

            _context.Partners.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<Partner?> MoveToPartnerAsync(int customerId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
                if (customer == null) return null;

                var partner = new Partner
                {
                    Name = customer.Name,
                    Email = customer.Email

                };

                _context.Partners.Add(partner);

                _context.Customers.Remove(customer);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return partner;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

