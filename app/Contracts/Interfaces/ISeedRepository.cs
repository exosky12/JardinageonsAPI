using Shared.Interfaces;

namespace Contracts.Interfaces;

public interface ISeedRepository<TSeed> : IGenericRepository<TSeed> where TSeed : class
{
    
}