using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace Azunt.ApplicationManagement;

public class ApplicationsTableBuilder
{
    private readonly string _masterConnectionString;
    private readonly ILogger<ApplicationsTableBuilder> _logger;

    public ApplicationsTableBuilder(string masterConnectionString, ILogger<ApplicationsTableBuilder> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(masterConnectionString);
        _masterConnectionString = masterConnectionString;
        _logger = logger;
    }

    public void BuildMasterDatabase()
    {
        BuildDatabase(_masterConnectionString, "master DB");
    }

    public void BuildTenantDatabases()
    {
        List<string> tenantConnectionStrings = GetTenantConnectionStrings();

        foreach (string connectionString in tenantConnectionStrings)
        {
            BuildDatabase(connectionString, "tenant DB");
        }
    }

    public void BuildDatabase(string connectionString, string targetName = "database")
    {
        string connTag = SafeConnDescriptor(connectionString);

        try
        {
            EnsureApplicationsTable(connectionString);
            _logger.LogInformation("Applications table processed ({Target}): {Conn}", targetName, connTag);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Conn} Error processing Applications table ({Target})", connTag, targetName);
        }
    }

    private List<string> GetTenantConnectionStrings()
    {
        List<string> result = new();

        using SqlConnection connection = new(_masterConnectionString);
        connection.Open();

        using SqlCommand command = new(
            "SELECT [ConnectionString] FROM [dbo].[Tenants] WHERE [ConnectionString] IS NOT NULL",
            connection);

        using SqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            object value = reader["ConnectionString"];

            if (value == DBNull.Value)
            {
                continue;
            }

            string? connectionString = value.ToString();

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                result.Add(connectionString);
            }
        }

        return result;
    }

    private void EnsureApplicationsTable(string connectionString)
    {
        using SqlConnection connection = new(connectionString);
        connection.Open();

        if (!TableExists(connection, "Applications"))
        {
            ExecuteNonQuery(connection, CreateTableSql);
            _logger.LogInformation("Applications table created.");
        }

        Dictionary<string, string> expectedColumns = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Active"] = "BIT NULL CONSTRAINT DF_Applications_Active DEFAULT((1))",
            ["AppFormat"] = "NVARCHAR(MAX) NULL",
            ["AppID"] = "NVARCHAR(MAX) NULL",
            ["AppStatus"] = "NVARCHAR(MAX) NULL",
            ["AppType"] = "NVARCHAR(MAX) NULL",
            ["CandidateID"] = "NVARCHAR(MAX) NULL",
            ["CandidatePortalURL"] = "NVARCHAR(MAX) NULL",
            ["CreatedAt"] = "DATETIMEOFFSET(7) NULL",
            ["CreatedBy"] = "NVARCHAR(70) NULL",
            ["DateCompleted"] = "DATETIMEOFFSET(7) NULL",
            ["DateIssued"] = "DATETIMEOFFSET(7) NULL",
            ["DocumentPortalURL"] = "NVARCHAR(MAX) NULL",
            ["DueDate"] = "DATETIMEOFFSET(7) NULL",
            ["EmployeeID"] = "BIGINT NULL",
            ["FileName"] = "NVARCHAR(MAX) NULL",
            ["FormData"] = "NVARCHAR(MAX) NULL",
            ["FormID"] = "NVARCHAR(MAX) NULL",
            ["Instructions"] = "NVARCHAR(MAX) NULL",
            ["InvestigationID"] = "BIGINT NULL",
            ["IssuedBy"] = "NVARCHAR(MAX) NULL",
            ["LicenseType"] = "NVARCHAR(MAX) NULL",
            ["Status"] = "NVARCHAR(MAX) NULL",
            ["VendorID"] = "BIGINT NULL",
            ["ContactID"] = "BIGINT NULL",
            ["PortalName"] = "NVARCHAR(MAX) NULL CONSTRAINT DF_Applications_PortalName DEFAULT(N'Hawaso')",
            ["Language"] = "NVARCHAR(255) NULL CONSTRAINT DF_Applications_Language DEFAULT(N'en-US')"
        };

        foreach (KeyValuePair<string, string> column in expectedColumns)
        {
            if (ColumnExists(connection, "Applications", column.Key))
            {
                continue;
            }

            ExecuteNonQuery(connection, $"ALTER TABLE [dbo].[Applications] ADD [{column.Key}] {column.Value};");
            _logger.LogInformation("Column added to Applications: {Column}", column.Key);
        }

        EnsureIndex(connection, "IX_Applications_EmployeeID", "CREATE INDEX [IX_Applications_EmployeeID] ON [dbo].[Applications]([EmployeeID]);", "EmployeeID");
        EnsureIndex(connection, "IX_Applications_InvestigationID", "CREATE INDEX [IX_Applications_InvestigationID] ON [dbo].[Applications]([InvestigationID]);", "InvestigationID");
        EnsureIndex(connection, "IX_Applications_VendorID", "CREATE INDEX [IX_Applications_VendorID] ON [dbo].[Applications]([VendorID]);", "VendorID");
        EnsureIndex(connection, "IX_Applications_ContactID", "CREATE INDEX [IX_Applications_ContactID] ON [dbo].[Applications]([ContactID]);", "ContactID");
    }

    private static bool TableExists(SqlConnection connection, string tableName)
    {
        using SqlCommand command = new(@"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName;", connection);
        command.Parameters.AddWithValue("@TableName", tableName);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static bool ColumnExists(SqlConnection connection, string tableName, string columnName)
    {
        using SqlCommand command = new(@"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = @TableName
  AND COLUMN_NAME = @ColumnName;", connection);
        command.Parameters.AddWithValue("@TableName", tableName);
        command.Parameters.AddWithValue("@ColumnName", columnName);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static bool IndexExists(SqlConnection connection, string indexName)
    {
        using SqlCommand command = new(@"
SELECT COUNT(*)
FROM sys.indexes
WHERE name = @IndexName
  AND object_id = OBJECT_ID(N'[dbo].[Applications]');", connection);
        command.Parameters.AddWithValue("@IndexName", indexName);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void EnsureIndex(SqlConnection connection, string indexName, string createSql, string requiredColumn)
    {
        if (!ColumnExists(connection, "Applications", requiredColumn) || IndexExists(connection, indexName))
        {
            return;
        }

        ExecuteNonQuery(connection, createSql);
    }

    private static void ExecuteNonQuery(SqlConnection connection, string sql)
    {
        using SqlCommand command = new(sql, connection);
        command.ExecuteNonQuery();
    }

    private static string SafeConnDescriptor(string connectionString)
    {
        try
        {
            SqlConnectionStringBuilder builder = new(connectionString);
            builder.Remove("Password");
            builder.Remove("Pwd");
            builder.Remove("User ID");
            builder.Remove("UID");
            builder.Remove("UserID");

            string server = builder.DataSource;
            string database = builder.InitialCatalog;

            if (!string.IsNullOrWhiteSpace(server) || !string.IsNullOrWhiteSpace(database))
            {
                return $"Server={server ?? "(unknown)"}; Database={database ?? "(unknown)"}";
            }
        }
        catch
        {
            // Fall back to hash.
        }

        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(connectionString ?? string.Empty));
        return $"Conn#{Convert.ToHexString(bytes)[..6]}";
    }

    public static void Run(IServiceProvider services, bool forMaster, string? optionalConnectionString = null)
    {
        try
        {
            ILogger<ApplicationsTableBuilder> logger = services.GetRequiredService<ILogger<ApplicationsTableBuilder>>();
            IConfiguration configuration = services.GetRequiredService<IConfiguration>();

            string? connectionString = optionalConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = configuration.GetConnectionString("DefaultConnection");
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("DefaultConnection is not configured.");
            }

            ApplicationsTableBuilder builder = new(connectionString, logger);

            if (forMaster)
            {
                builder.BuildMasterDatabase();
            }
            else
            {
                builder.BuildTenantDatabases();
            }
        }
        catch (Exception ex)
        {
            ILogger<ApplicationsTableBuilder>? fallbackLogger = services.GetService<ILogger<ApplicationsTableBuilder>>();
            fallbackLogger?.LogError(ex, "Error while processing Applications table.");
        }
    }

    private const string CreateTableSql = @"
CREATE TABLE [dbo].[Applications](
    [ID] BIGINT IDENTITY(1,1) NOT NULL,
    [Active] BIT NULL CONSTRAINT [DF_Applications_Active] DEFAULT((1)),
    [AppFormat] NVARCHAR(MAX) NULL,
    [AppID] NVARCHAR(MAX) NULL,
    [AppStatus] NVARCHAR(MAX) NULL,
    [AppType] NVARCHAR(MAX) NULL,
    [CandidateID] NVARCHAR(MAX) NULL,
    [CandidatePortalURL] NVARCHAR(MAX) NULL,
    [CreatedAt] DATETIMEOFFSET(7) NULL,
    [CreatedBy] NVARCHAR(70) NULL,
    [DateCompleted] DATETIMEOFFSET(7) NULL,
    [DateIssued] DATETIMEOFFSET(7) NULL,
    [DocumentPortalURL] NVARCHAR(MAX) NULL,
    [DueDate] DATETIMEOFFSET(7) NULL,
    [EmployeeID] BIGINT NULL,
    [FileName] NVARCHAR(MAX) NULL,
    [FormData] NVARCHAR(MAX) NULL,
    [FormID] NVARCHAR(MAX) NULL,
    [Instructions] NVARCHAR(MAX) NULL,
    [InvestigationID] BIGINT NULL,
    [IssuedBy] NVARCHAR(MAX) NULL,
    [LicenseType] NVARCHAR(MAX) NULL,
    [Status] NVARCHAR(MAX) NULL,
    [VendorID] BIGINT NULL,
    [ContactID] BIGINT NULL,
    [PortalName] NVARCHAR(MAX) NULL CONSTRAINT [DF_Applications_PortalName] DEFAULT(N'Hawaso'),
    [Language] NVARCHAR(255) NULL CONSTRAINT [DF_Applications_Language] DEFAULT(N'en-US'),
    CONSTRAINT [PK_Applications] PRIMARY KEY CLUSTERED ([ID] ASC)
);";
}
