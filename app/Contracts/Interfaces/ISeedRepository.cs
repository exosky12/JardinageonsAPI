using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface ISeedRepository<TInput,TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
}
