using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;

namespace TradeAutoService.Domain.Entities.Maintenance
{
    public class MaintenanceTask : BaseEntity
    {
        [Required]
        public int MaintenanceRequestId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public bool IsCompleted { get; set; } = false;

        public int Order { get; set; } = 1; // Порядок выполнения

        // Навигационное свойство
        public virtual MaintenanceRequest MaintenanceRequest { get; set; }
    }
}
