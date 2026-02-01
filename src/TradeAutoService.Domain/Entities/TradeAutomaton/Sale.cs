using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using TradeAutoService.Domain.Entities.Common;

namespace TradeAutoService.Domain.Entities.TradeAutomaton
{
    public class Sale : BaseEntity
    {
        [Required]
        public int TradeAutomatonId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public DateTime SaleDate { get; set; }

        [Required]
        public decimal CashAmount { get; set; }

        [Required]
        public decimal NonCashAmount { get; set; }

        // Навигационные свойства
        public virtual TradeAutomaton TradeAutomaton { get; set; }
        public virtual Product Product { get; set; }
    }
}
