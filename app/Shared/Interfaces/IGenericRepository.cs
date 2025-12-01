using System.Linq.Expressions;
using Shared.Utils;

namespace Shared.Interfaces;

public interface IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class 
{
    Task<TOutput?> GetById(object id);

    Task<PagingResult<TOutput>> GetAll(Expression<Func<TInput, bool>>? filter = null, int index = 0, int count = 10,
        params string[] includeProperties);

    Task<TOutput?> Create(TInput item);
    Task<TOutput?> Update(object id, TInput item);

    Task<bool> Delete(object id);
}

public interface IGenericRepository<T> : IGenericRepository<T, T> where T : class;
