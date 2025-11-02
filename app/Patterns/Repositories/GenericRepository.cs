using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Patterns.Repositories
{
    public class GenericRepository<TEntity> where TEntity : class
    {
        private DbContext Context { get; set; }
        private DbSet<TEntity> Set { get; set; }

        public GenericRepository(DbContext context)
        {
            Context = context;
            Set = Context.Set<TEntity>();
        }

        public virtual TEntity? GetById(object id)
            => Set.Find(id);

        public virtual IEnumerable<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null,
            int index = 0, int count = 10,
            params string[] includeProperties)
            => GetItems(filter, null, index, count, includeProperties);

        public virtual IEnumerable<TEntity> GetItems(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            int index = 0, int count = 10,
            params string[] includeProperties)
            => GetItems(null, orderBy, index, count, includeProperties);

        public virtual IEnumerable<TEntity> GetItems(int index = 0, int count = 10,
            params string[] includeProperties)
            => GetItems(null, null, index, count, includeProperties);

        public virtual IEnumerable<TEntity> GetItems(Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            int index = 0, int count = 10,
            params string[] includeProperties)
        {
            IQueryable<TEntity> query = Set;
            if (filter != null)
            {
                query = query.Where(filter);
            }

            foreach (string includeProperty in includeProperties)
            {
                query = query.Include(includeProperty);
            }

            if (orderBy != null)
            {
                query = orderBy(query);
            }

            return query.Skip(index * count)
                .Take(count)
                .ToList();
        }
    }
}