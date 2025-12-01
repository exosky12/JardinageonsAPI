using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IVegetableRepository<TInput,TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
}
