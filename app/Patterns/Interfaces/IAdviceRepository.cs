using Services.Interfaces;

namespace Patterns.Interfaces;

public interface IAdviceRepository<TAdvice> : IGenericRepository<TAdvice> where TAdvice : class
{
    
}