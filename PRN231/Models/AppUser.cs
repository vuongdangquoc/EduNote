using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using System.Data;
using System;
using System.ComponentModel.DataAnnotations;
using PRN231.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRN231.Models
{
    public class AppUser
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(256)]
        public string Password { get; set; }

        public string? ImageUrl { get; set; }

        public string? BankAccount { get; set; }
        public string? BankNumber { get; set; }

        public DateTime? PremiumExpiryDate { get; set; }

        [Required]
        [EnumDataType(typeof(UserRole))]
        public UserRole Role { get; set; } = UserRole.User;

        public bool IsActive { get; set; } = true;

        public int ReportViolationCount { get; set; } = 0;

        public DateTime? ReportBanUntil { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        [MaxLength(6)]
        public string? Otp { get; set; }

        public DateTime? OtpTimeout { get; set; }

        public bool HasPassword { get; set; } = false;
        // Ví rút
        public decimal DepositWallet { get; set; } = 0.0m;
        // Ví nạp
        public decimal WithdrawWallet { get; set; } = 0.0m;
        public bool IsRequest { get; set; } = false;

        // Đăng ký
        public bool IsEmailConfirmed { get; set; } = false;
        public string EmailConfirmationToken { get; set; }
        // Quên mật khẩu
        public string? PasswordResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }
        // Mô tả người dùng
        //public string Description { get; set; }

        public virtual ICollection<FlashcardSet> FlashcardSets { get; set; } = new List<FlashcardSet>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

        [InverseProperty("User")]
        public virtual ICollection<Report> UserReports { get; set; } = new List<Report>();

        [InverseProperty("Moderator")]
        public virtual ICollection<Report> ModeratedReports { get; set; } = new List<Report>();

        public virtual ICollection<Payment> PaymentReports { get; set; } = new List<Payment>();

        public virtual ICollection<RevenueShare> RevenueShareReports { get;set; } = new List<RevenueShare>();

        public virtual ICollection<ModeratorLog> ModeratorLogReports { get; set;} = new List<ModeratorLog>();

        public virtual Limit Limit { get; set; }
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public ICollection<Reading> Readings { get; set; } = new List<Reading>();
        public ICollection<Test> Tests { get; set; } = new List<Test>();

    }
}
