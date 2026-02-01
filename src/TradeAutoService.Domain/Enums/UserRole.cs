using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Enums
{
    public enum UserRole
    {
        SuperAdmin = 1,     // Супер администратор
        Franchiser = 2,     // Франчайзер
        Franchisee = 3,     // Франчайзи
        Engineer = 4,       // Инженер (техник)
        Accountant = 5,     // Бухгалтер
        Manager = 6         // Менеджер
    }
}
