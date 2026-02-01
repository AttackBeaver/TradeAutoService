using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Enums
{
    public enum AutomatonStatus
    {
        Working = 1,        // Работает
        OutOfOrder = 2,     // Вышел из строя
        UnderMaintenance = 3, // В ремонте/на обслуживании
        Offline = 4         // Нет связи
    }
}
