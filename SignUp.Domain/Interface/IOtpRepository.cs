using SignUp.Domain.Entities;

namespace SignUp.Domain.Interface
{
    public interface IOtpRepository
    {
        Task<OtpRecord> CreateAsync(OtpRecord otpRecord);
        Task<OtpRecord> GetValidOtpRecordAsync(string email, string otp);
        Task<bool> MarkAsUsedAsync(int id);
    }
}
