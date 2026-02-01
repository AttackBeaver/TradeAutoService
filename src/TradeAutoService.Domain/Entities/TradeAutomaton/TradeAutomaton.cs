using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using TradeAutoService.Domain.Entities.Common;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Entities.TradeAutomaton
{
    public class TradeAutomaton : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string Model { get; set; }

        [Required]
        [MaxLength(50)]
        public string SerialNumber { get; set; }

        [Required]
        [MaxLength(50)]
        public string InventoryNumber { get; set; }

        [Required]
        public int CompanyId { get; set; }

        public int? ModemId { get; set; }

        [MaxLength(200)]
        public string Location { get; set; }

        [MaxLength(500)]
        public string Address { get; set; }

        [Required]
        public DateTime ManufactureDate { get; set; }

        [Required]
        public DateTime CommissioningDate { get; set; }

        public DateTime? LastVerificationDate { get; set; }

        public DateTime? NextVerificationDate { get; set; }

        [Range(0, int.MaxValue)]
        public int ResourceHours { get; set; } = 0; // Ресурс в часах

        public DateTime? NextMaintenanceDate { get; set; }

        [Range(1, 20)]
        public int MaintenanceDuration { get; set; } = 2; // Время обслуживания в часах

        [Required]
        public AutomatonStatus Status { get; set; } = AutomatonStatus.Working;

        [MaxLength(50)]
        public string CountryOfOrigin { get; set; } = "Россия";

        public DateTime? InventoryDate { get; set; }

        // Мониторинг (динамические данные)
        public decimal CashAmount { get; set; } = 0;
        public bool HasInternetConnection { get; set; } = true;
        public DateTime? LastOnline { get; set; }

        // Координаты для карты
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        // Навигационные свойства
        public virtual Company.Company Company { get; set; }
        public virtual Modem Modem { get; set; }
        public virtual ICollection<Maintenance.MaintenanceRequest> MaintenanceRequests { get; set; }
        public virtual ICollection<Sale> Sales { get; set; }
        public virtual ICollection<AutomatonEvent> Events { get; set; }

        public TradeAutomaton()
        {
            MaintenanceRequests = new HashSet<Maintenance.MaintenanceRequest>();
            Sales = new HashSet<Sale>();
            Events = new HashSet<AutomatonEvent>();
        }
    }
}
