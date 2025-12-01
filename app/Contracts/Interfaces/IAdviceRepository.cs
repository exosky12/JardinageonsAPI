using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface IAdviceRepository<TInput, TOutput> : IGenericRepository<TInput,TOutput> where TInput : class where TOutput : class
{
}
