using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IGardenRepository<TInput, TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
    
}

public interface IGardenRepository<T> : IGardenRepository<T, T> where T : class
{
    
}