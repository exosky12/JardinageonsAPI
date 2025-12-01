using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IVegetableRepository<TInput,TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
}

public interface IVegetableRepository<T> : IVegetableRepository<T, T> where T : class
{
    
}