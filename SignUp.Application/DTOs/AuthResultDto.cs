namespace SignUp.Api.DTOs
{
    public class AuthResultDto
    {
        public bool Succeeded { get; set; }
        public string Token { get; set; }
        public CompanyResponseDto Company { get; set; }
        public string Message { get; set; }
    }
}
