using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;

namespace TradeAutoService.Domain.Entities.Maintenance
{
    public class SparePart : BaseEntity
    {
        [Required]
        public int MaintenanceRequestId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string PartNumber { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(0, double.MaxValue)]
        public decimal? UnitPrice { get; set; }

        [MaxLength(100)]
        public string Manufacturer { get; set; }

        // Навигационное свойство
        public virtual MaintenanceRequest MaintenanceRequest { get; set; }
    }
}
