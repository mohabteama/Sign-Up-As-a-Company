using Microsoft.EntityFrameworkCore;
using SignUp.Domain.Entities;
using SignUp.Domain.Interface;
using SignUp.Infrastructure.Data;

namespace SignUp.Infrastructure.Repositories
{
    public class OtpRepository : IOtpRepository
    {
        private readonly ApplicationDbContext _context;

        public OtpRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OtpRecord> CreateAsync(OtpRecord otpRecord)
        {
            await _context.OtpRecords.AddAsync(otpRecord);
             _context.SaveChangesAsync();
            return otpRecord;
        }

        public async Task<OtpRecord> GetValidOtpRecordAsync(string email, string otp)
        {
            return await _context.OtpRecords
                .FirstOrDefaultAsync(o =>
                    o.Email == email &&
                    o.Otp == otp &&
                    o.ExpiryTime > DateTime.UtcNow &&
                    !o.IsUsed);
        }

        public async Task<bool> MarkAsUsedAsync(int id)
        {
            var record = await _context.OtpRecords.FindAsync(id);
            if (record == null) return false;

            record.IsUsed = true;
            _context.OtpRecords.Update(record);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
