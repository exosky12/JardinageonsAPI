using Shared.Enums;

namespace Services.Interfaces
{
    public interface IGenericService<T> : IDisposable where T : class
    {
        Task<T?> GetById(long id);

        Task<IEnumerable<T>> GetAll(OrderingCriteria criterium = OrderingCriteria.None, int index = 0,
            int count = 10);
        
    }
}