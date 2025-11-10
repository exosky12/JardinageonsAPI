using Shared.Enums;

namespace Services.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetById(long id);
    Task<IEnumerable<T>> GetAll(OrderingCriteria criteria = OrderingCriteria.None, int index = 0, int count = 10);
    Task<T?> Create(T entity);
    Task<T?> Update(T entity);
    Task<bool> Delete(long id);
}