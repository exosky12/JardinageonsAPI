using System.Linq.Expressions;
using Contracts.Interfaces;
using Entities;
using EntityFramework.DbContexts;
using Services;

namespace ModelToEntity.Repositories;

public class SeedEntityRepository: GenericRepository<SeedEntity>, ISeedRepository<SeedEntity>
{
    public SeedEntityRepository(JardinageonsDbContext context) : base(context) { }
    
}