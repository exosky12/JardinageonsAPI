using Shared.Enums;

namespace Shared.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetById(long id);
    Task<IEnumerable<T>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10);
    Task<T?> Create(T dto);
    Task<T?> Update(T dto);
    Task<bool> Delete(long id);
}