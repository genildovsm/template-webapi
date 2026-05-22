using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace Infrastructure.Persistence.Repositories
{
    public class GlobalRepository<T>(AppDbContext context) : IGlobalRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _context = context;

        public async Task<T?> GetById(long id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public IQueryable<T> Get(Expression<Func<T, bool>> predicado)
        {
            return _context.Set<T>().Where(predicado);
        }

        public async Task<T> Create(T entidade)
        {
            await _context.Set<T>().AddAsync(entidade);
            await _context.SaveChangesAsync();

            return entidade;
        }


        public async Task<IList<T>> GetAsync(
            Expression<Func<T,bool>>? predicado, 
            string includesEntidades = "",
            string campoOrdenacao = "",
            bool ascendente = true)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking<T>().Where(predicado ?? (x => true));

            PropertyInfo? atributoOrdenacao = typeof(T).GetProperty(campoOrdenacao,
                            BindingFlags.IgnoreCase |
                            BindingFlags.Public |
                            BindingFlags.Instance);

            if (string.IsNullOrWhiteSpace(campoOrdenacao) || atributoOrdenacao is null) 
                return await query.ToListAsync<T>();

            var parametro = Expression.Parameter(typeof(T), "x");
            var propriedadeAcesso = Expression.MakeMemberAccess(parametro, atributoOrdenacao);
            var lambda = Expression.Lambda(propriedadeAcesso, parametro);

            var modoOrdenacao = ascendente ? "OrderBy" : "OrderByDescending";

            var expressao = Expression.Call(
                typeof(Queryable),
                modoOrdenacao,
                [typeof(T), atributoOrdenacao.PropertyType],
                query.Expression,
                Expression.Quote(lambda)
            );

            return await query.Provider.CreateQuery<T>(expressao).ToListAsync<T>();
        }


        //public async Task<ICollection<T>> GetAsync(Expression<Func<T, bool>> predicado, string campoOrdenacao = "", bool ascendente = true)
        //{
        //    IQueryable<T> query = _context.Set<T>().Where(predicado);

        //    if (!string.IsNullOrWhiteSpace(campoOrdenacao))
        //    {
        //        var propertyInfo = typeof(T).GetProperty(campoOrdenacao,
        //            System.Reflection.BindingFlags.IgnoreCase |
        //            System.Reflection.BindingFlags.Public |
        //            System.Reflection.BindingFlags.Instance);

        //        if (propertyInfo != null)
        //        {
        //            var parameter = Expression.Parameter(typeof(T), "x");
        //            var propertyAccess = Expression.MakeMemberAccess(parameter, propertyInfo);
        //            var lambda = Expression.Lambda(propertyAccess, parameter);

        //            var methodName = ascendente ? "OrderBy" : "OrderByDescending";

        //            var resultExpression = Expression.Call(
        //                typeof(Queryable),
        //                methodName,
        //                [typeof(T), propertyInfo.PropertyType],
        //                query.Expression,
        //                Expression.Quote(lambda)
        //            );

        //            query = query.Provider.CreateQuery<T>(resultExpression);
        //        }
        //    }

        //    return await query.ToListAsync();
        //}
    }
}
