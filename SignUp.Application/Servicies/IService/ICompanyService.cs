using SignUp.Api.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignUp.Application.Servicies.IService
{
    public interface ICompanyService
    {
        Task<(bool Succeeded, string Message, string Otp)> RegisterCompanyAsync(CompanyRegistrationDto dto);
        Task<(bool Succeeded, string Message)> VerifyOtpAsync(OtpVerificationDto dto);
        Task<(bool Succeeded, string Message)> SetPasswordAsync(SetPasswordDto dto);
        Task<AuthResultDto> LoginAsync(LoginDto dto);
    }
}
