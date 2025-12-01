using Entities;
using EntityFramework.DbContexts;
using Microsoft.EntityFrameworkCore;
using Services;

namespace Patterns.UnitOfWork;
public class JardinageonsUnitOfWork : IDisposable
{
    public JardinageonsDbContext Context { get; private set; }
    public JardinageonsUnitOfWork(DbContextOptions<JardinageonsDbContext> options) : this(new JardinageonsDbContext(options)) { }

    public JardinageonsUnitOfWork(JardinageonsDbContext context)
    {
        Context = context;
        Context.Database.EnsureCreated();
    }

    public JardinageonsUnitOfWork() : this(new JardinageonsDbContext()) { }

    public GenericRepository<SeedEntity> SeedRepository
    {
        get
        {
            if (seedRepository == null)
            {
                seedRepository = new GenericRepository<SeedEntity>(Context);
            }
            return seedRepository;
        }
    }

    private bool disposed = false;

    

    private GenericRepository<SeedEntity>? seedRepository;
    protected virtual void Dispose(bool disposing)
    {
        if (!this.disposed && disposing)
        {
            Context.Dispose();
        }
        this.disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }


}