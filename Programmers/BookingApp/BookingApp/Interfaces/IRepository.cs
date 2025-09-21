using System.Linq.Expressions;

namespace BookingApp.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {
        IEnumerable<TEntity> Get(
           Expression<Func<TEntity, bool>> filter = null,
           Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
           params string[] includeProperties);

        TEntity GetById(object id);
        void Create(TEntity entity);
        void Update(TEntity entityToUpdate);
        void Delete(object id);
        void Delete(TEntity entityToDelete);
        void Save();
        Task AddAsync(TEntity entity);
        Task<List<TEntity>> GetAllAsync();
        Task SaveAsync();
        Task<TEntity?> GetByIdAsync(object id, params Expression<Func<TEntity, object>>[] includes);
        Task<List<TEntity>> GetAsync(
            Expression<Func<TEntity, bool>>? filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
            string? includeProperties = null
        );
        Task<List<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);
        Task UpdateAsync(TEntity entityToUpdate);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);
    }
}
