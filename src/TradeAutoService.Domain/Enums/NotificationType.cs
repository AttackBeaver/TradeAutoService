using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Enums
{
    public enum NotificationType
    {
        Critical = 1,       // Критическое
        Warning = 2,        // Предупреждение
        Info = 3,           // Информационное
        Success = 4         // Успех
    }
}
