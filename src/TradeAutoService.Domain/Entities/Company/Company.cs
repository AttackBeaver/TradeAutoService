using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;

namespace TradeAutoService.Domain.Entities.Company
{
    public class Company : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string LegalAddress { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [MaxLength(12)]
        public string TaxId { get; set; } // ИНН

        [MaxLength(15)]
        public string RegistrationNumber { get; set; } // ОГРН

        public bool IsActive { get; set; } = true;

        // Навигационные свойства
        public virtual ICollection<TradeAutomaton.TradeAutomaton> TradeAutomatons { get; set; }
        public virtual ICollection<User.User> Users { get; set; }

        public Company()
        {
            TradeAutomatons = new HashSet<TradeAutomaton.TradeAutomaton>();
            Users = new HashSet<User.User>();
        }
    }
}
