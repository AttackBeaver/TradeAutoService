using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Entities.Maintenance
{
    public class MaintenanceRequest : BaseEntity
    {
        [Required]
        public int TradeAutomatonId { get; set; }

        public int? AssignedEngineerId { get; set; }

        [Required]
        public MaintenanceType Type { get; set; }

        [Required]
        public MaintenanceStatus Status { get; set; } = MaintenanceStatus.New;

        [Required]
        public DateTime RequestDate { get; set; }

        public DateTime? ScheduledDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? CompletionDate { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [MaxLength(2000)]
        public string Result { get; set; }

        [Range(1, 10)]
        public int Priority { get; set; } = 5;

        // Время затраченное (в часах)
        public decimal? ActualHours { get; set; }

        // Навигационные свойства
        public virtual TradeAutomaton.TradeAutomaton TradeAutomaton { get; set; }
        public virtual User.User AssignedEngineer { get; set; }
        public virtual ICollection<MaintenanceTask> Tasks { get; set; }
        public virtual ICollection<SparePart> SpareParts { get; set; }

        public MaintenanceRequest()
        {
            Tasks = new HashSet<MaintenanceTask>();
            SpareParts = new HashSet<SparePart>();
        }
    }
}
