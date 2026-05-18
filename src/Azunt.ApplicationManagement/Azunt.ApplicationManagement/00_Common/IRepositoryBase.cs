using System.Collections.Generic;
using System.Threading.Tasks;

namespace Azunt.ApplicationManagement;

public interface IRepositoryBase<TEntity, TId> where TEntity : class
{
    Task<TEntity> AddAsync(TEntity entity);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> GetByIdAsync(TId id);
    Task<bool> UpdateAsync(TEntity entity);
    Task<bool> DeleteAsync(TId id);
}
