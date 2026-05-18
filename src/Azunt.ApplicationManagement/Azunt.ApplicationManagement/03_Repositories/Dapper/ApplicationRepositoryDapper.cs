using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Azunt.ApplicationManagement;

public class ApplicationRepositoryDapper : IApplicationRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ApplicationRepositoryDapper> _logger;

    public ApplicationRepositoryDapper(string connectionString, ILoggerFactory loggerFactory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
        _logger = loggerFactory.CreateLogger<ApplicationRepositoryDapper>();
    }

    private SqlConnection GetConnection() => new(_connectionString);

    public async Task<Application> AddAsync(Application entity)
    {
        entity.Active ??= true;
        entity.CreatedAt ??= DateTimeOffset.UtcNow;
        entity.DateIssued ??= DateTimeOffset.UtcNow;
        entity.PortalName ??= "Hawaso";
        entity.Language ??= "en-US";

        const string sql = @"
INSERT INTO [dbo].[Applications] (
[Active], [AppFormat], [AppID], [AppStatus], [AppType], [CandidateID], [CandidatePortalURL],
    [CreatedAt], [CreatedBy], [DateCompleted], [DateIssued], [DocumentPortalURL], [DueDate],
    [EmployeeID], [FileName], [FormData], [FormID], [Instructions], [InvestigationID], [IssuedBy],
    [LicenseType], [Status], [VendorID], [ContactID], [PortalName], [Language]
)
OUTPUT INSERTED.[ID]
VALUES (
@Active, @AppFormat, @AppId, @AppStatus, @AppType, @CandidateId, @CandidatePortalUrl,
    @CreatedAt, @CreatedBy, @DateCompleted, @DateIssued, @DocumentPortalUrl, @DueDate,
    @EmployeeId, @FileName, @FormData, @FormId, @Instructions, @InvestigationId, @IssuedBy,
    @LicenseType, @Status, @VendorId, @ContactId, @PortalName, @Language
);";

        using SqlConnection connection = GetConnection();
        entity.Id = await connection.ExecuteScalarAsync<long>(sql, entity);
        return entity;
    }

    public async Task<IEnumerable<Application>> GetAllAsync()
    {
        const string sql = @"
SELECT
    [ID] AS [Id],
    [Active],
    [AppFormat],
    [AppID] AS [AppId],
    [AppStatus],
    [AppType],
    [CandidateID] AS [CandidateId],
    [CandidatePortalURL] AS [CandidatePortalUrl],
    [CreatedAt],
    [CreatedBy],
    [DateCompleted],
    [DateIssued],
    [DocumentPortalURL] AS [DocumentPortalUrl],
    [DueDate],
    [EmployeeID] AS [EmployeeId],
    [FileName],
    [FormData],
    [FormID] AS [FormId],
    [Instructions],
    [InvestigationID] AS [InvestigationId],
    [IssuedBy],
    [LicenseType],
    [Status],
    [VendorID] AS [VendorId],
    [ContactID] AS [ContactId],
    [PortalName],
    [Language]
FROM [dbo].[Applications]
ORDER BY [ID] DESC;";

        using SqlConnection connection = GetConnection();
        return await connection.QueryAsync<Application>(sql);
    }

    public async Task<Application> GetByIdAsync(long id)
    {
        const string sql = @"
SELECT
    [ID] AS [Id],
    [Active],
    [AppFormat],
    [AppID] AS [AppId],
    [AppStatus],
    [AppType],
    [CandidateID] AS [CandidateId],
    [CandidatePortalURL] AS [CandidatePortalUrl],
    [CreatedAt],
    [CreatedBy],
    [DateCompleted],
    [DateIssued],
    [DocumentPortalURL] AS [DocumentPortalUrl],
    [DueDate],
    [EmployeeID] AS [EmployeeId],
    [FileName],
    [FormData],
    [FormID] AS [FormId],
    [Instructions],
    [InvestigationID] AS [InvestigationId],
    [IssuedBy],
    [LicenseType],
    [Status],
    [VendorID] AS [VendorId],
    [ContactID] AS [ContactId],
    [PortalName],
    [Language]
FROM [dbo].[Applications]
WHERE [ID] = @Id;";

        using SqlConnection connection = GetConnection();
        return await connection.QueryFirstOrDefaultAsync<Application>(sql, new { Id = id }) ?? new Application();
    }

    public async Task<bool> UpdateAsync(Application entity)
    {
        entity.PortalName ??= "Hawaso";
        entity.Language ??= "en-US";

        const string sql = @"
UPDATE [dbo].[Applications]
SET
[Active] = @Active,
    [AppFormat] = @AppFormat,
    [AppID] = @AppId,
    [AppStatus] = @AppStatus,
    [AppType] = @AppType,
    [CandidateID] = @CandidateId,
    [CandidatePortalURL] = @CandidatePortalUrl,
    [CreatedAt] = @CreatedAt,
    [CreatedBy] = @CreatedBy,
    [DateCompleted] = @DateCompleted,
    [DateIssued] = @DateIssued,
    [DocumentPortalURL] = @DocumentPortalUrl,
    [DueDate] = @DueDate,
    [EmployeeID] = @EmployeeId,
    [FileName] = @FileName,
    [FormData] = @FormData,
    [FormID] = @FormId,
    [Instructions] = @Instructions,
    [InvestigationID] = @InvestigationId,
    [IssuedBy] = @IssuedBy,
    [LicenseType] = @LicenseType,
    [Status] = @Status,
    [VendorID] = @VendorId,
    [ContactID] = @ContactId,
    [PortalName] = @PortalName,
    [Language] = @Language
WHERE [ID] = @Id;";

        using SqlConnection connection = GetConnection();
        return await connection.ExecuteAsync(sql, entity) > 0;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        const string sql = "DELETE FROM [dbo].[Applications] WHERE [ID] = @Id;";
        using SqlConnection connection = GetConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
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
        DynamicParameters parameters = new();
        StringBuilder where = new(" WHERE 1 = 1 ");

        ApplyParentFilter(where, parameters, parentIdentifier, category);
        ApplySearch(where, parameters, searchField, searchQuery);

        string orderBy = GetOrderBy(sortOrder);
        parameters.Add("Offset", Math.Max(0, pageIndex) * Math.Max(1, pageSize));
        parameters.Add("PageSize", Math.Max(1, pageSize));

        string sql = $@"
SELECT COUNT(*) FROM [dbo].[Applications] {where};
SELECT
    [ID] AS [Id],
    [Active],
    [AppFormat],
    [AppID] AS [AppId],
    [AppStatus],
    [AppType],
    [CandidateID] AS [CandidateId],
    [CandidatePortalURL] AS [CandidatePortalUrl],
    [CreatedAt],
    [CreatedBy],
    [DateCompleted],
    [DateIssued],
    [DocumentPortalURL] AS [DocumentPortalUrl],
    [DueDate],
    [EmployeeID] AS [EmployeeId],
    [FileName],
    [FormData],
    [FormID] AS [FormId],
    [Instructions],
    [InvestigationID] AS [InvestigationId],
    [IssuedBy],
    [LicenseType],
    [Status],
    [VendorID] AS [VendorId],
    [ContactID] AS [ContactId],
    [PortalName],
    [Language]
FROM [dbo].[Applications]
{where}
{orderBy}
OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

        using SqlConnection connection = GetConnection();
        using SqlMapper.GridReader grid = await connection.QueryMultipleAsync(sql, parameters);
        int totalCount = await grid.ReadFirstAsync<int>();
        IEnumerable<Application> items = await grid.ReadAsync<Application>();

        return new ArticleSet<Application, int>(items, totalCount);
    }

    public Task<bool> MoveUpAsync(long id) => Task.FromResult(false);

    public Task<bool> MoveDownAsync(long id) => Task.FromResult(false);

    private static void ApplyParentFilter<TParentIdentifier>(StringBuilder where, DynamicParameters parameters, TParentIdentifier parentIdentifier, string category)
    {
        if (parentIdentifier is null || !long.TryParse(parentIdentifier.ToString(), out long id) || id <= 0)
        {
            return;
        }

        string? column = category?.ToLowerInvariant() switch
        {
            "employee" or "employeeid" => "EmployeeID",
            "investigation" or "investigationid" => "InvestigationID",
            "vendor" or "vendorid" => "VendorID",
            "contact" or "contactid" => "ContactID",
            _ => null
        };

        if (column is null)
        {
            return;
        }

        where.Append($" AND [{column}] = @ParentId ");
        parameters.Add("ParentId", id);
    }

    private static void ApplySearch(StringBuilder where, DynamicParameters parameters, string searchField, string searchQuery)
    {
        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return;
        }

        string? column = searchField?.ToLowerInvariant() switch
        {
            "appid" => "AppID",
            "appstatus" => "AppStatus",
            "apptype" => "AppType",
            "candidateid" => "CandidateID",
            "formid" => "FormID",
            "status" => "Status",
            "licensetype" => "LicenseType",
            _ => null
        };

        parameters.Add("SearchQuery", $"%{searchQuery.Trim()}%");

        if (column is null)
        {
            where.Append(" AND ([AppID] LIKE @SearchQuery OR [AppStatus] LIKE @SearchQuery OR [AppType] LIKE @SearchQuery OR [CandidateID] LIKE @SearchQuery OR [FormID] LIKE @SearchQuery OR [Status] LIKE @SearchQuery OR [LicenseType] LIKE @SearchQuery) ");
            return;
        }

        where.Append($" AND [{column}] LIKE @SearchQuery ");
    }

    private static string GetOrderBy(string sortOrder)
    {
        return sortOrder switch
        {
            "Id" => "ORDER BY [ID] ASC",
            "IdDesc" => "ORDER BY [ID] DESC",
            "AppId" => "ORDER BY [AppID] ASC",
            "AppIdDesc" => "ORDER BY [AppID] DESC",
            "DateIssued" => "ORDER BY [DateIssued] ASC",
            "DateIssuedDesc" => "ORDER BY [DateIssued] DESC",
            "DateCompleted" => "ORDER BY [DateCompleted] ASC",
            "DateCompletedDesc" => "ORDER BY [DateCompleted] DESC",
            "Status" => "ORDER BY [Status] ASC",
            "StatusDesc" => "ORDER BY [Status] DESC",
            _ => "ORDER BY [ID] DESC"
        };
    }
}
