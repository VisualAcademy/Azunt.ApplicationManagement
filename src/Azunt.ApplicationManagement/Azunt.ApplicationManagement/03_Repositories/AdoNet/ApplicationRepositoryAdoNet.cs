using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Text;

namespace Azunt.ApplicationManagement;

public class ApplicationRepositoryAdoNet : IApplicationRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ApplicationRepositoryAdoNet> _logger;

    public ApplicationRepositoryAdoNet(string connectionString, ILoggerFactory loggerFactory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
        _logger = loggerFactory.CreateLogger<ApplicationRepositoryAdoNet>();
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
        using SqlCommand command = new(sql, connection);
        AddParameters(command, entity);

        await connection.OpenAsync();
        object? result = await command.ExecuteScalarAsync();
        entity.Id = Convert.ToInt64(result);
        return entity;
    }

    public async Task<IEnumerable<Application>> GetAllAsync()
    {
        List<Application> items = new();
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
        using SqlCommand command = new(sql, connection);
        await connection.OpenAsync();

        using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadApplication(reader));
        }

        return items;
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
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await connection.OpenAsync();
        using SqlDataReader reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? ReadApplication(reader) : new Application();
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
        using SqlCommand command = new(sql, connection);
        AddParameters(command, entity);
        command.Parameters.AddWithValue("@Id", entity.Id);

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        const string sql = "DELETE FROM [dbo].[Applications] WHERE [ID] = @Id;";

        using SqlConnection connection = GetConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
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
        List<Application> items = new();
        StringBuilder where = new(" WHERE 1 = 1 ");
        List<SqlParameter> parameters = new();

        ApplyParentFilter(where, parameters, parentIdentifier, category);
        ApplySearch(where, parameters, searchField, searchQuery);

        string orderBy = GetOrderBy(sortOrder);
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

        parameters.Add(new SqlParameter("@Offset", SqlDbType.Int) { Value = Math.Max(0, pageIndex) * Math.Max(1, pageSize) });
        parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = Math.Max(1, pageSize) });

        using SqlConnection connection = GetConnection();
        using SqlCommand command = new(sql, connection);
        command.Parameters.AddRange(parameters.ToArray());

        await connection.OpenAsync();
        using SqlDataReader reader = await command.ExecuteReaderAsync();

        int totalCount = 0;
        if (await reader.ReadAsync())
        {
            totalCount = reader.GetInt32(0);
        }

        await reader.NextResultAsync();
        while (await reader.ReadAsync())
        {
            items.Add(ReadApplication(reader));
        }

        return new ArticleSet<Application, int>(items, totalCount);
    }

    public Task<bool> MoveUpAsync(long id) => Task.FromResult(false);

    public Task<bool> MoveDownAsync(long id) => Task.FromResult(false);

    private static void AddParameters(SqlCommand command, Application entity)
    {
        command.Parameters.AddWithValue("@Active", ToDb(entity.Active));
        command.Parameters.AddWithValue("@AppFormat", ToDb(entity.AppFormat));
        command.Parameters.AddWithValue("@AppId", ToDb(entity.AppId));
        command.Parameters.AddWithValue("@AppStatus", ToDb(entity.AppStatus));
        command.Parameters.AddWithValue("@AppType", ToDb(entity.AppType));
        command.Parameters.AddWithValue("@CandidateId", ToDb(entity.CandidateId));
        command.Parameters.AddWithValue("@CandidatePortalUrl", ToDb(entity.CandidatePortalUrl));
        command.Parameters.AddWithValue("@CreatedAt", ToDb(entity.CreatedAt));
        command.Parameters.AddWithValue("@CreatedBy", ToDb(entity.CreatedBy));
        command.Parameters.AddWithValue("@DateCompleted", ToDb(entity.DateCompleted));
        command.Parameters.AddWithValue("@DateIssued", ToDb(entity.DateIssued));
        command.Parameters.AddWithValue("@DocumentPortalUrl", ToDb(entity.DocumentPortalUrl));
        command.Parameters.AddWithValue("@DueDate", ToDb(entity.DueDate));
        command.Parameters.AddWithValue("@EmployeeId", ToDb(entity.EmployeeId));
        command.Parameters.AddWithValue("@FileName", ToDb(entity.FileName));
        command.Parameters.AddWithValue("@FormData", ToDb(entity.FormData));
        command.Parameters.AddWithValue("@FormId", ToDb(entity.FormId));
        command.Parameters.AddWithValue("@Instructions", ToDb(entity.Instructions));
        command.Parameters.AddWithValue("@InvestigationId", ToDb(entity.InvestigationId));
        command.Parameters.AddWithValue("@IssuedBy", ToDb(entity.IssuedBy));
        command.Parameters.AddWithValue("@LicenseType", ToDb(entity.LicenseType));
        command.Parameters.AddWithValue("@Status", ToDb(entity.Status));
        command.Parameters.AddWithValue("@VendorId", ToDb(entity.VendorId));
        command.Parameters.AddWithValue("@ContactId", ToDb(entity.ContactId));
        command.Parameters.AddWithValue("@PortalName", ToDb(entity.PortalName));
        command.Parameters.AddWithValue("@Language", ToDb(entity.Language));
    }

    private static object ToDb(object? value) => value ?? DBNull.Value;

    private static void ApplyParentFilter<TParentIdentifier>(StringBuilder where, List<SqlParameter> parameters, TParentIdentifier parentIdentifier, string category)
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
        parameters.Add(new SqlParameter("@ParentId", SqlDbType.BigInt) { Value = id });
    }

    private static void ApplySearch(StringBuilder where, List<SqlParameter> parameters, string searchField, string searchQuery)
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

        parameters.Add(new SqlParameter("@SearchQuery", SqlDbType.NVarChar) { Value = $"%{searchQuery.Trim()}%" });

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

    private static Application ReadApplication(SqlDataReader reader)
    {
        return new Application
        {
            Id = GetInt64(reader, "Id") ?? 0,
            Active = GetBoolean(reader, "Active"),
            AppFormat = GetString(reader, "AppFormat"),
            AppId = GetString(reader, "AppId"),
            AppStatus = GetString(reader, "AppStatus"),
            AppType = GetString(reader, "AppType"),
            CandidateId = GetString(reader, "CandidateId"),
            CandidatePortalUrl = GetString(reader, "CandidatePortalUrl"),
            CreatedAt = GetDateTimeOffset(reader, "CreatedAt"),
            CreatedBy = GetString(reader, "CreatedBy"),
            DateCompleted = GetDateTimeOffset(reader, "DateCompleted"),
            DateIssued = GetDateTimeOffset(reader, "DateIssued"),
            DocumentPortalUrl = GetString(reader, "DocumentPortalUrl"),
            DueDate = GetDateTimeOffset(reader, "DueDate"),
            EmployeeId = GetInt64(reader, "EmployeeId"),
            FileName = GetString(reader, "FileName"),
            FormData = GetString(reader, "FormData"),
            FormId = GetString(reader, "FormId"),
            Instructions = GetString(reader, "Instructions"),
            InvestigationId = GetInt64(reader, "InvestigationId"),
            IssuedBy = GetString(reader, "IssuedBy"),
            LicenseType = GetString(reader, "LicenseType"),
            Status = GetString(reader, "Status"),
            VendorId = GetInt64(reader, "VendorId"),
            ContactId = GetInt64(reader, "ContactId"),
            PortalName = GetString(reader, "PortalName"),
            Language = GetString(reader, "Language")
        };
    }

    private static string? GetString(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static long? GetInt64(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);
    }

    private static bool? GetBoolean(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetBoolean(ordinal);
    }

    private static DateTimeOffset? GetDateTimeOffset(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTimeOffset(ordinal);
    }
}
