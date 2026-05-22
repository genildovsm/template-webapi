using Domain.Entities;
using System.Linq.Expressions;

namespace Domain.Interfaces
{
    public interface IGlobalRepository<T> where T : BaseEntity
    {
        public Task<T?> GetById(long id);

        public IQueryable<T> Get(Expression<Func<T, bool>> predicado);

        public Task<T> Create(T entidade);

        public Task<IList<T>> GetAsync(
            Expression<Func<T, bool>>? predicado,
            string includesEntidades = "",
            string campoOrdenacao = "",
            bool ascendente = true);
    }
}
