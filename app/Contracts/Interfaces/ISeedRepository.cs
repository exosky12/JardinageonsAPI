using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface ISeedRepository<TInput,TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
    
}

public interface ISeedRepository<T> : ISeedRepository<T, T> where T : class
{
    
}