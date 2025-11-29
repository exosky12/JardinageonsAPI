using Shared.Enums;
using Shared.Interfaces;
using Shared.Utils;

namespace Contracts.Interfaces;

public interface ISeedRepository<TInput,TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
    
}

public interface ISeedRepository<T> : ISeedRepository<T, T> where T : class
{
    Task<PagingResult<TSeed>> GetAll(OrderingCriteria criterium = OrderingCriteria.None,
        int index = 0, int count = 10);

}