using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignUp.Domain.Entities
{
    public class Company
    {
        [Key]
        public string Id { get; set; }
        public string companyArabicName { get; set; }
        public string companyEnglishName { get; set; }
        public string emailAddress { get; set; }
        public string phoneNumber { get; set; } 
        public string websiteURL { get; set; }
        public string? companyLogo { get; set; }
        public string? PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}