using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Azunt.ApplicationManagement;

public class ApplicationRepository : IApplicationRepository
{
    private readonly ApplicationDbContextFactory _factory;
    private readonly ILogger<ApplicationRepository> _logger;
    private readonly string? _connectionString;

    public ApplicationRepository(ApplicationDbContextFactory factory, ILoggerFactory loggerFactory)
    {
        _factory = factory;
        _logger = loggerFactory.CreateLogger<ApplicationRepository>();
    }

    public ApplicationRepository(ApplicationDbContextFactory factory, ILoggerFactory loggerFactory, string connectionString)
    {
        _factory = factory;
        _logger = loggerFactory.CreateLogger<ApplicationRepository>();
        _connectionString = connectionString;
    }

    private ApplicationDbContext CreateContext()
    {
        return string.IsNullOrWhiteSpace(_connectionString)
            ? _factory.CreateDbContext()
            : _factory.CreateDbContext(_connectionString);
    }

    public async Task<Application> AddAsync(Application entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using ApplicationDbContext context = CreateContext();

        entity.Active ??= true;
        entity.CreatedAt ??= DateTimeOffset.UtcNow;
        entity.DateIssued ??= DateTimeOffset.UtcNow;
        entity.PortalName ??= "Hawaso";
        entity.Language ??= "en-US";

        context.Applications.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }

    public async Task<IEnumerable<Application>> GetAllAsync()
    {
        await using ApplicationDbContext context = CreateContext();
        return await context.Applications
            .OrderByDescending(application => application.Id)
            .ToListAsync();
    }

    public async Task<Application> GetByIdAsync(long id)
    {
        await using ApplicationDbContext context = CreateContext();

        return await context.Applications
            .FirstOrDefaultAsync(application => application.Id == id)
            ?? new Application();
    }

    public async Task<bool> UpdateAsync(Application entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await using ApplicationDbContext context = CreateContext();

        entity.PortalName ??= "Hawaso";
        entity.Language ??= "en-US";

        context.Attach(entity);
        context.Entry(entity).State = EntityState.Modified;

        try
        {
            return await context.SaveChangesAsync() > 0;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex, "Application update failed because the row was not found. Id: {Id}", entity.Id);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(long id)
    {
        await using ApplicationDbContext context = CreateContext();
        Application? entity = await context.Applications.FirstOrDefaultAsync(application => application.Id == id);

        if (entity is null)
        {
            return false;
        }

        context.Applications.Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<ArticleSet<Application, int>> GetAllAsync<TParentIdentifier>(
        int pageIndex,
        int pageSize,
        string searchField,
        string searchQuery,
        string sortOrder,
        TParentIdentifier parentIdentifier,
        string category = "")
    {
        await using ApplicationDbContext context = CreateContext();

        IQueryable<Application> query = context.Applications.AsQueryable();

        query = ApplyParentFilter(query, parentIdentifier, category);
        query = ApplySearch(query, searchField, searchQuery);
        query = ApplySort(query, sortOrder);

        int totalCount = await query.CountAsync();

        List<Application> items = await query
            .Skip(Math.Max(0, pageIndex) * Math.Max(1, pageSize))
            .Take(Math.Max(1, pageSize))
            .ToListAsync();

        return new ArticleSet<Application, int>(items, totalCount);
    }

    public Task<bool> MoveUpAsync(long id)
    {
        return Task.FromResult(false);
    }

    public Task<bool> MoveDownAsync(long id)
    {
        return Task.FromResult(false);
    }

    private static IQueryable<Application> ApplyParentFilter<TParentIdentifier>(
        IQueryable<Application> query,
        TParentIdentifier parentIdentifier,
        string category)
    {
        if (parentIdentifier is null)
        {
            return query;
        }

        if (!long.TryParse(parentIdentifier.ToString(), out long id) || id <= 0)
        {
            return query;
        }

        return category?.ToLowerInvariant() switch
        {
            "employee" or "employeeid" => query.Where(application => application.EmployeeId == id),
            "investigation" or "investigationid" => query.Where(application => application.InvestigationId == id),
            "vendor" or "vendorid" => query.Where(application => application.VendorId == id),
            "contact" or "contactid" => query.Where(application => application.ContactId == id),
            _ => query
        };
    }

    private static IQueryable<Application> ApplySearch(IQueryable<Application> query, string searchField, string searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return query;
        }

        string keyword = searchQuery.Trim();

        return searchField?.ToLowerInvariant() switch
        {
            "appid" => query.Where(application => application.AppId != null && application.AppId.Contains(keyword)),
            "appstatus" => query.Where(application => application.AppStatus != null && application.AppStatus.Contains(keyword)),
            "apptype" => query.Where(application => application.AppType != null && application.AppType.Contains(keyword)),
            "candidateid" => query.Where(application => application.CandidateId != null && application.CandidateId.Contains(keyword)),
            "formid" => query.Where(application => application.FormId != null && application.FormId.Contains(keyword)),
            "status" => query.Where(application => application.Status != null && application.Status.Contains(keyword)),
            "licensetype" => query.Where(application => application.LicenseType != null && application.LicenseType.Contains(keyword)),
            _ => query.Where(application =>
                (application.AppId != null && application.AppId.Contains(keyword)) ||
                (application.AppStatus != null && application.AppStatus.Contains(keyword)) ||
                (application.AppType != null && application.AppType.Contains(keyword)) ||
                (application.CandidateId != null && application.CandidateId.Contains(keyword)) ||
                (application.FormId != null && application.FormId.Contains(keyword)) ||
                (application.Status != null && application.Status.Contains(keyword)) ||
                (application.LicenseType != null && application.LicenseType.Contains(keyword)))
        };
    }

    private static IQueryable<Application> ApplySort(IQueryable<Application> query, string sortOrder)
    {
        return sortOrder switch
        {
            "Id" => query.OrderBy(application => application.Id),
            "IdDesc" => query.OrderByDescending(application => application.Id),
            "AppId" => query.OrderBy(application => application.AppId),
            "AppIdDesc" => query.OrderByDescending(application => application.AppId),
            "DateIssued" => query.OrderBy(application => application.DateIssued),
            "DateIssuedDesc" => query.OrderByDescending(application => application.DateIssued),
            "DateCompleted" => query.OrderBy(application => application.DateCompleted),
            "DateCompletedDesc" => query.OrderByDescending(application => application.DateCompleted),
            "Status" => query.OrderBy(application => application.Status),
            "StatusDesc" => query.OrderByDescending(application => application.Status),
            _ => query.OrderByDescending(application => application.Id)
        };
    }
}
