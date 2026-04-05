using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection; // ✅ Required for Expression<>
using System.Linq.Dynamic.Core; // ✅ Add this

namespace AMS.Service.Helper
{
    public static class QueryFilterHelper
    {
        public static IQueryable<T> ApplyTextFilter<T>(IQueryable<T> source, Expression<Func<T, string>> property, string filterValue)
        {
            if (string.IsNullOrWhiteSpace(filterValue))
                return source;

            var loweredFilter = filterValue.ToLower();
            var parameter = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.Invoke(property, parameter);

            var notNull = Expression.NotEqual(propertyAccess, Expression.Constant(null, typeof(string)));
            var toLowerCall = Expression.Call(propertyAccess, nameof(string.ToLower), Type.EmptyTypes);
            var containsCall = Expression.Call(toLowerCall, nameof(string.Contains), Type.EmptyTypes, Expression.Constant(loweredFilter));
            var body = Expression.AndAlso(notNull, containsCall);

            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
            return source.Where(lambda);
        }


        public static IQueryable<T> ApplyDecimalFilter<T>(IQueryable<T> source, Expression<Func<T, decimal?>> property, decimal? filterValue)
        {
            if (!filterValue.HasValue)
                return source;

            var parameter = property.Parameters[0];
            var propertyAccess = property.Body;

            var hasValue = Expression.Property(propertyAccess, nameof(Nullable<decimal>.HasValue));
            var value = Expression.Property(propertyAccess, nameof(Nullable<decimal>.Value));

            var equals = Expression.Equal(
                value,
                Expression.Constant(filterValue.Value)
            );

            var body = Expression.AndAlso(hasValue, equals);
            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

            return source.Where(lambda);
        }


        public static IQueryable<T> ApplyDecimalRangeFilter<T>(IQueryable<T> source, Expression<Func<T, decimal>> property, decimal? minValue, decimal? maxValue)
        {
            if (!minValue.HasValue && !maxValue.HasValue)
                return source;

            var parameter = property.Parameters[0];
            var propertyAccess = property.Body;

            if (minValue.HasValue)
            {
                var minExpression = Expression.GreaterThanOrEqual(
                    propertyAccess,
                    Expression.Constant(minValue.Value)
                );

                var minLambda = Expression.Lambda<Func<T, bool>>(minExpression, parameter);
                source = source.Where(minLambda);
            }

            if (maxValue.HasValue)
            {
                var maxExpression = Expression.LessThanOrEqual(
                    propertyAccess,
                    Expression.Constant(maxValue.Value)
                );

                var maxLambda = Expression.Lambda<Func<T, bool>>(maxExpression, parameter);
                source = source.Where(maxLambda);
            }

            return source;
        }





        public static IQueryable<T> ApplyIdAsStringFilter<T>(IQueryable<T> source, Expression<Func<T, int?>> property, string filterValue)
        {
            if (string.IsNullOrWhiteSpace(filterValue))
                return source;

            var loweredFilter = filterValue.ToLower();
            var parameter = Expression.Parameter(typeof(T), "x");
            var propertyAccess = Expression.Invoke(property, parameter);

            var hasValue = Expression.Property(propertyAccess, nameof(Nullable<int>.HasValue));
            var value = Expression.Property(propertyAccess, nameof(Nullable<int>.Value));
            var toString = Expression.Call(value, nameof(int.ToString), Type.EmptyTypes);
            var toLower = Expression.Call(toString, nameof(string.ToLower), Type.EmptyTypes);
            var contains = Expression.Call(toLower, nameof(string.Contains), Type.EmptyTypes, Expression.Constant(loweredFilter));
            var body = Expression.AndAlso(hasValue, contains);

            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
            return source.Where(lambda);
        }
        public static IQueryable<T> ApplySorting<T>(IQueryable<T> query, string sort)
        {
            if (!string.IsNullOrWhiteSpace(sort))
            {
                return query.OrderBy(sort);
            }

            // 🟢 Default Sort: Id DESC if exists
            var prop = typeof(T).GetProperty("Id");
            if (prop != null)
            {
                return query.OrderBy("Id descending");
            }

            // 🟡 Fallback: first property asc
            var firstProp = typeof(T).GetProperties().First().Name;
            return query.OrderBy(firstProp);
        }

        //public static IQueryable<T> ApplySorting<T>(IQueryable<T> query, string sort, string defaultSortColumn = "Id")
        //{
        //    if (string.IsNullOrWhiteSpace(sort))
        //        return query.OrderByDescending(e => EF.Property<object>(e, defaultSortColumn));

        //    var sortParts = sort.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        //    var sortColumn = sortParts[0];
        //    var isDescending = sortParts.Length > 1 &&
        //                       sortParts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);

        //    var propertyInfo = typeof(T).GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        //    if (propertyInfo == null)
        //        return query.OrderByDescending(e => EF.Property<object>(e, defaultSortColumn));

        //    return isDescending
        //        ? query.OrderByDescending(e => EF.Property<object>(e, propertyInfo.Name))
        //        : query.OrderBy(e => EF.Property<object>(e, propertyInfo.Name));
        //}
        //public static IQueryable<T> ApplySorting1<T>(IQueryable<T> query, string sort)
        //{
        //    if (!string.IsNullOrWhiteSpace(sort))
        //    {
        //        query = query.OrderBy(sort);
        //    }
        //    return query;
        //}

    }

}

