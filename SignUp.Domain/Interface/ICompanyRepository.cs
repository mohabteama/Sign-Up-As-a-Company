using SignUp.Domain.Entities;

namespace SignUp.Domain.Interface
{
    public interface ICompanyRepository
    {
        Task<Company> GetByEmailAsync(string email);
        Task<Company> CreateAsync(Company user);
        Task<bool> UpdatePasswordAsync(string email, string passwordHash);
        Task<bool> EmailExistsAsync(string email);
    }
}
