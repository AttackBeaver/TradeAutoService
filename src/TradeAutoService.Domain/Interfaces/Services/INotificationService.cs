using System;
using System.Collections.Generic;
using System.Text;
using TradeAutoService.Domain.Enums;

namespace TradeAutoService.Domain.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendNotificationAsync(string message, NotificationType type, int? userId = null);
        Task SendPushNotificationAsync(string deviceToken, string title, string body);
        Task SendEmailNotificationAsync(string email, string subject, string body);
        Task LogNotificationAsync(string message, NotificationType type, int? userId = null);
    }
}
