using Services.Interfaces;

namespace Patterns.Interfaces;

public interface ISeedRepository<TSeed> : IGenericRepository<TSeed> where TSeed : class
{
    
}