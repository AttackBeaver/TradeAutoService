using System;
using System.Collections.Generic;
using System.Text;
using TradeAutoService.Domain.Entities.Common;

namespace TradeAutoService.Domain.Extensions
{
    public static class EntityExtensions
    {
        public static IQueryable<T> WhereNotDeleted<T>(this IQueryable<T> query)
            where T : BaseEntity
        {
            return query.Where(x => !x.IsDeleted);
        }

        public static IQueryable<T> WhereActive<T>(this IQueryable<T> query)
            where T : BaseEntity
        {
            return query.WhereNotDeleted();
        }
    }
}
