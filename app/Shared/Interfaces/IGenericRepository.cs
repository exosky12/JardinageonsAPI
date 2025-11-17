using System.Linq.Expressions;
using Entities;

namespace Shared.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetById(object id);

    Task<IEnumerable<T?>> GetAll(Expression<Func<T, bool>>? filter = null, int index = 0, int count = 10,
        params string[] includeProperties);

    Task<T?> Create(T item);
    Task<T?> Update(object id, T item);

    Task<bool> Delete(object id);
}