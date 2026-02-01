using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Entities.User
{
    public class User : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [MaxLength(50)]
        public string MiddleName { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [Required]
        public byte[] PasswordHash { get; set; }

        [Required]
        public byte[] PasswordSalt { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public int? CompanyId { get; set; }

        [Required]
        [MaxLength(20)]
        public string EmployeeId { get; set; } // Табельный номер

        public DateTime? LastLoginDate { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        // Для мобильных инженеров
        public string? Specialization { get; set; } // Модели автоматов, которые может обслуживать
        public int MaxDailyTasks { get; set; } = 8; // Максимум задач в день

        // Навигационные свойства
        public virtual Company.Company Company { get; set; }

        // Метод для получения полного имени
        public string GetFullName()
        {
            return $"{LastName} {FirstName} {MiddleName}".Trim();
        }
    }
}
