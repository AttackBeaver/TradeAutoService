using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Enums
{
    public enum MaintenanceType
    {
        Planned = 1,        // Плановое ТО
        Emergency = 2,      // Аварийное
        Corrective = 3,     // Корректирующее
        Installation = 4    // Установка
    }
}
