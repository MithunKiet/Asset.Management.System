using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper.Extension
{

    /// <summary>
    /// Provides enterprise-style LINQ extension methods for IQueryable queries.
    /// </summary>
    public static class QueryableExtensions
    {
        /// <summary>
        /// Conditionally applies a filter expression to the query.
        /// </summary>
        public static IQueryable<TEntity> WhereIf<TEntity>(
            this IQueryable<TEntity> source,
            bool condition,
            Expression<Func<TEntity, bool>> predicate)
        {
            return condition ? source.Where(predicate) : source;
        }

        /// <summary>
        /// Applies dynamic sorting based on comma-separated fields and directions.
        /// Example input: "FirstName asc, CreatedDate desc".
        /// </summary>
        public static IQueryable<TEntity> ApplyDynamicSorting<TEntity>(this IQueryable<TEntity> source, string sortExpression, Func<IQueryable<TEntity>, string, string, IOrderedQueryable<TEntity>> applyOrderingFunc)
        {
            if (string.IsNullOrWhiteSpace(sortExpression))
                return source;

            IOrderedQueryable<TEntity> orderedQuery = null;

            foreach (var sortField in sortExpression.Split(','))
            {
                var parts = sortField.Trim().Split(' ');
                var fieldName = parts[0].ToLower();
                var direction = parts.Length > 1 ? parts[1].ToLower() : "asc";

                orderedQuery = applyOrderingFunc(source, fieldName, direction);
                source = orderedQuery;
            }

            return source;
        }

        public static IQueryable<T> ApplyFilters<T, TFilter>(this IQueryable<T> query, TFilter filter)
        {
            var filterProps = typeof(TFilter).GetProperties();

            foreach (var prop in filterProps)
            {
                var value = prop.GetValue(filter);

                if (value == null) continue;
                // check if target entity has same property
                var entityProp = typeof(T).GetProperty(prop.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (entityProp == null) continue; // skip if not found

                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.PropertyOrField(parameter, prop.Name);

                Expression body = null;

                if (prop.PropertyType == typeof(string))
                {
                    var strValue = value as string;
                    if (!string.IsNullOrWhiteSpace(strValue))
                    {
                        var notNull = Expression.NotEqual(property, Expression.Constant(null));
                        var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                        var constant = Expression.Constant(strValue, typeof(string));
                        var containsCall = Expression.Call(property, containsMethod, constant);
                        body = Expression.AndAlso(notNull, containsCall);
                    }
                }
                else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                {
                    var constant = Expression.Constant(value);
                    body = Expression.Equal(property, constant);
                }
                else if (prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(DateTime?))
                {
                    var constant = Expression.Constant(value);
                    body = Expression.Equal(property, constant);
                }

                if (body != null)
                {
                    var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);
                    query = query.Where(lambda);
                }
            }

            return query;
        }
        /// <summary>
        /// Apply dynamic sorting.
        /// </summary>
        public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
            {
                // Default sort by Id descending if exists
                var idProp = typeof(T).GetProperty("Id");
                if (idProp != null)
                {
                    query = query.OrderByDescending(r => EF.Property<object>(r, "Id"));
                }
                return query;
            }

            bool isDescending = sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
            string sortColumn = sort.Split(' ')[0];

            var entityProp = typeof(T).GetProperty(sortColumn, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (entityProp == null)
            {
                // fallback default
                query = query.OrderByDescending(r => EF.Property<object>(r, "Id"));
                return query;
            }

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, entityProp.Name);

            var lambda = Expression.Lambda(property, parameter);

            string methodName = isDescending ? "OrderByDescending" : "OrderBy";

            var resultExp = Expression.Call(
                typeof(Queryable),
                methodName,
                new Type[] { typeof(T), entityProp.PropertyType },
                query.Expression,
                Expression.Quote(lambda));

            return query.Provider.CreateQuery<T>(resultExp);
        }
    }
}


