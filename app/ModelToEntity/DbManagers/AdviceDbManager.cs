using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class AdviceDbManager : GenericRepository<AdviceEntity>, IAdviceRepository<AdviceEntity, AdviceEntity>
{
    public AdviceDbManager(JardinageonsDbContext context) : base(context)
    {
    }
}
