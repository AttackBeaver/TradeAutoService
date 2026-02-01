using System;
using System.Collections.Generic;
using System.Text;

namespace TradeAutoService.Domain.Interfaces.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        // Методы для получения репозиториев
        IRepository<T> GetRepository<T>() where T : class;

        // Сохранение изменений
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        // Начало транзакции
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        // Коммит транзакции
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        // Откат транзакции
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    }
}
