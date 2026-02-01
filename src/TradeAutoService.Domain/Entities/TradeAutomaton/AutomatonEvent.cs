using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Entities.TradeAutomaton
{
    public class AutomatonEvent : BaseEntity
    {
        [Required]
        public int TradeAutomatonId { get; set; }

        [Required]
        [MaxLength(100)]
        public string EventType { get; set; } // "jammed", "low_product", "no_change", "overheat"

        [Required]
        public NotificationType Severity { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime EventTime { get; set; }

        public bool IsResolved { get; set; } = false;
        public DateTime? ResolvedTime { get; set; }

        // Навигационное свойство
        public virtual TradeAutomaton TradeAutomaton { get; set; }
    }

}
