using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IHarvestRepository<TInput, TOutput> : IGenericRepository<TInput, TOutput>
    where TInput : class where TOutput : class
{
}
