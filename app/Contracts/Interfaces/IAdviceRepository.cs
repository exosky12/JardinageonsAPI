using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IAdviceRepository<TAdvice> : IGenericRepository<TAdvice> where TAdvice : class
{
    
}