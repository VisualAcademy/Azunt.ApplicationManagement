using System.Threading.Tasks;

namespace Azunt.ApplicationManagement;

public interface IApplicationRepository : IApplicationRepositoryBase
{
    Task<ArticleSet<Application, int>> GetAllAsync<TParentIdentifier>(
        int pageIndex,
        int pageSize,
        string searchField,
        string searchQuery,
        string sortOrder,
        TParentIdentifier parentIdentifier,
        string category = "");

    Task<bool> MoveUpAsync(long id);

    Task<bool> MoveDownAsync(long id);
}
