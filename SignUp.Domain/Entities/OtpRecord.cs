using System.ComponentModel.DataAnnotations;

namespace SignUp.Domain.Entities
{
    public class OtpRecord
    {
        [Key]
        public int Id { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Otp { get; set; }

        public DateTime ExpiryTime { get; set; }

        public bool IsUsed { get; set; } = false;
    }
}
