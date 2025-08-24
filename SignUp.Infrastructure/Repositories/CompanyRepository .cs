using Microsoft.EntityFrameworkCore;
using SignUp.Domain.Entities;
using SignUp.Domain.Interface;
using SignUp.Infrastructure.Data;

namespace SignUp.Infrastructure.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Company> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLower();

            return await _context.Companies
                .FirstOrDefaultAsync(u => u.emailAddress != null && u.emailAddress.ToLower() == normalizedEmail);
        }
        public async Task<bool> UpdatePasswordAsync(string email, string passwordHash)
        {
            var company = await GetByEmailAsync(email);
            if (company == null) return false;

            company.PasswordHash = passwordHash;
            _context.Companies.Update(company);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Company> CreateAsync(Company user)
        {
            await _context.Companies.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Companies.AnyAsync(u => u.emailAddress == email);
        }
    }
}
