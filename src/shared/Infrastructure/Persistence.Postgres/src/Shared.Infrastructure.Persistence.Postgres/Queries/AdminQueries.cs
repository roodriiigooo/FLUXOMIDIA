using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Persistence.Postgres.Queries;

public class AdminQueries
{
    private readonly string _connectionString;
    private readonly ILogger<AdminQueries> _logger;

    private static readonly List<string> ExpectedProcessingTasks = new()
    {
        "VideoTranscode_1080p", "AudioExtraction_MP3", "SubtitleGeneration_SRT"
    };

    public AdminQueries(IConfiguration configuration, ILogger<AdminQueries> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        _logger = logger;
    }

    public Task<IEnumerable<UserDto>> GetAllUsersAsync(string? searchTerm = null)
    {
        _logger.LogWarning("O método GetAllUsersAsync em AdminQueries está obsoleto e não deve ser chamado. A lógica foi movida para o AuthService.Api");
        return Task.FromResult(new List<UserDto>().AsEnumerable());
    }

    public async Task<PagedResult<AssetDto>> GetAllAssetsAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var whereClause = new StringBuilder();
        var queryParams = new DynamicParameters();

        queryParams.Add("@Offset", (pageNumber - 1) * pageSize);
        queryParams.Add("@Limit", pageSize);

        if (!string.IsNullOrWhiteSpace(searchTerm) && Guid.TryParse(searchTerm, out var assetId))
        {
            whereClause.Append(@"WHERE m.""Id"" = @AssetId");
            queryParams.Add("@AssetId", assetId);
        }
        else if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            whereClause.Append(@"WHERE m.""OriginalFileName"" ILIKE @SearchTerm OR u.""Username"" ILIKE @SearchTerm");
            queryParams.Add("@SearchTerm", $"%{searchTerm}%");
        }

        var countSql = $@"
            SELECT COUNT(m.""Id"") 
            FROM ""MediaAssets"" AS m 
            INNER JOIN ""Users"" AS u ON m.""UserId"" = u.""Id"" 
            {whereClause}";

        var dataSql = $@"
            SELECT m.""Id"", m.""UserId"", u.""Username"", m.""OriginalFileName"", 
                   m.""Status""::text AS ""Status"", m.""CreatedAt"", p.""DesiredDistributionChannels"", p.""Tasks""
            FROM ""MediaAssets"" AS m
            INNER JOIN ""Users"" AS u ON m.""UserId"" = u.""Id""
            LEFT JOIN ""ProcessingJobs"" AS p ON m.""Id"" = p.""MediaAssetId""
            {whereClause}
            ORDER BY m.""CreatedAt"" DESC
            OFFSET @Offset LIMIT @Limit";

        await using var connection = new NpgsqlConnection(_connectionString);
        await using var multi = await connection.QueryMultipleAsync(countSql + ";" + dataSql, queryParams);

        var totalCount = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<AssetDto>()).ToList();

        return new PagedResult<AssetDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }

    public async Task<PagedResult<JobStatusDto>> GetAllJobsAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var whereClause = new StringBuilder();
        var queryParams = new DynamicParameters();

        queryParams.Add("@Offset", (pageNumber - 1) * pageSize);
        queryParams.Add("@Limit", pageSize);

        if (!string.IsNullOrWhiteSpace(searchTerm) && Guid.TryParse(searchTerm, out var jobId))
        {
            whereClause.Append(@"WHERE p.""Id"" = @JobId");
            queryParams.Add("@JobId", jobId);
        }
        else if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            whereClause.Append(@"WHERE u.""Username"" ILIKE @SearchTerm OR m.""OriginalFileName"" ILIKE @SearchTerm");
            queryParams.Add("@SearchTerm", $"%{searchTerm}%");
        }

        var countSql = $@"
            SELECT COUNT(p.""Id"")
            FROM ""ProcessingJobs"" AS p
            INNER JOIN ""MediaAssets"" AS m ON p.""MediaAssetId"" = m.""Id""
            INNER JOIN ""Users"" as u ON m.""UserId"" = u.""Id""
            {whereClause}";

        var dataSql = $@"
            SELECT p.""Id"" AS ""JobId"", p.""MediaAssetId"" AS ""AssetId"", p.""Status""::text AS ""Status"",
                   p.""Tasks"", p.""DesiredDistributionChannels"", m.""UserId"", u.""Username"", m.""OriginalFileName""
            FROM ""ProcessingJobs"" AS p
            INNER JOIN ""MediaAssets"" AS m ON p.""MediaAssetId"" = m.""Id""
            INNER JOIN ""Users"" as u ON m.""UserId"" = u.""Id""
            {whereClause}
            ORDER BY m.""CreatedAt"" DESC
            OFFSET @Offset LIMIT @Limit";

        await using var connection = new NpgsqlConnection(_connectionString);
        await using var multi = await connection.QueryMultipleAsync(countSql + ";" + dataSql, queryParams);

        var totalCount = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<JobStatusDto>()).ToList();

        foreach (var job in items)
        {
            if (job.Status == "Started")
            {
                var completedTaskTypes = job.Tasks.Select(t => t.TaskType).ToList();
                var pendingTaskTypes = ExpectedProcessingTasks.Except(completedTaskTypes);
                foreach (var taskType in pendingTaskTypes)
                {
                    job.Tasks.Add(new ProcessingTaskDto(
                        taskType, "Aguardando início...", TaskStatusDto.Pending, null));
                }
            }
        }
        return new PagedResult<JobStatusDto> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }
}