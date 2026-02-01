using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Enums
{
    public enum MaintenanceStatus
    {
        New = 1,            // Новая заявка
        Assigned = 2,       // Назначена исполнителю
        InProgress = 3,     // В работе
        Completed = 4,      // Завершена
        Cancelled = 5,      // Отменена
        OnHold = 6          // Приостановлена
    }
}
