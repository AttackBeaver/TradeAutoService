using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Entities.TradeAutomaton
{
    public class Modem : BaseEntity
    {
        [Required]
        [MaxLength(15)]
        public string IMEI { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        [MaxLength(50)]
        public string Operator { get; set; } = "МТС";

        public ConnectionType ConnectionType { get; set; } = ConnectionType.Mobile4G;

        public bool IsActive { get; set; } = true;

        // Сигнал (0-100%)
        public int SignalStrength { get; set; } = 100;

        // Навигационное свойство
        public virtual TradeAutomaton TradeAutomaton { get; set; }
    }
}
