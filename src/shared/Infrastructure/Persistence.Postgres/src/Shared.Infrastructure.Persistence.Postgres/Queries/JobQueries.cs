using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Persistence.Postgres.Queries;

public class JobQueries
{
    private readonly string _connectionString;
    private readonly ILogger<JobQueries> _logger;

    private static readonly List<string> ExpectedProcessingTasks = new()
    {
        "VideoTranscode_1080p",
        "AudioExtraction_MP3",
        "SubtitleGeneration_SRT"
    };

    public JobQueries(IConfiguration configuration, ILogger<JobQueries> logger)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        _logger = logger;
    }

    public async Task<JobStatusDto?> GetJobStatusByMediaAssetIdAsync(Guid mediaAssetId)
    {
        const string sql = @"
            SELECT
                p.""Id"" AS ""JobId"", 
                p.""MediaAssetId"" AS ""AssetId"", 
                p.""Status""::text AS ""Status"",
                p.""Tasks"", 
                p.""DesiredDistributionChannels"", 
                m.""UserId""
            FROM ""ProcessingJobs"" AS p
            INNER JOIN ""MediaAssets"" AS m ON p.""MediaAssetId"" = m.""Id""
            WHERE p.""MediaAssetId"" = @MediaAssetId";

        await using var connection = new NpgsqlConnection(_connectionString);
        var jobFromDb = await connection.QueryFirstOrDefaultAsync<JobStatusDto>(sql, new { MediaAssetId = mediaAssetId });

        if (jobFromDb is null)
        {
            _logger.LogWarning("DAPPER QUERY: Nenhum Job encontrado no banco de dados para o MediaAssetId: {MediaAssetId}", mediaAssetId);
            return null;
        }

        var completedTaskTypes = jobFromDb.Tasks.Select(t => t.TaskType).ToList();
        var pendingTaskTypes = ExpectedProcessingTasks.Except(completedTaskTypes);

        foreach (var taskType in pendingTaskTypes)
        {
            jobFromDb.Tasks.Add(new ProcessingTaskDto(
                taskType,
                "Aguardando início...",
                TaskStatusDto.Pending,
                null));
        }

        return jobFromDb;
    }

    public async Task<PagedResult<JobStatusDto>> GetJobsByUserIdAsync(Guid userId, string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var whereClause = new StringBuilder(@"WHERE m.""UserId"" = @UserId");
        var queryParams = new DynamicParameters();

        queryParams.Add("@UserId", userId);
        queryParams.Add("@Offset", (pageNumber - 1) * pageSize);
        queryParams.Add("@Limit", pageSize);

        if (!string.IsNullOrWhiteSpace(searchTerm) && Guid.TryParse(searchTerm, out var jobId))
        {
            whereClause.Append(@" AND p.""Id"" = @JobId");
            queryParams.Add("@JobId", jobId);
        }
        else if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            whereClause.Append(@" AND m.""OriginalFileName"" ILIKE @SearchTerm");
            queryParams.Add("@SearchTerm", $"%{searchTerm}%");
        }

        var countSql = $@"
            SELECT COUNT(p.""Id"")
            FROM ""ProcessingJobs"" AS p
            INNER JOIN ""MediaAssets"" AS m ON p.""MediaAssetId"" = m.""Id""
            INNER JOIN ""Users"" AS u ON m.""UserId"" = u.""Id""
            {whereClause}";

        var dataSql = $@"
            SELECT
                p.""Id"" AS ""JobId"", p.""MediaAssetId"" AS ""AssetId"", p.""Status""::text AS ""Status"",
                p.""Tasks"", p.""DesiredDistributionChannels"", m.""UserId"", u.""Username""
            FROM ""ProcessingJobs"" AS p
            INNER JOIN ""MediaAssets"" AS m ON p.""MediaAssetId"" = m.""Id""
            INNER JOIN ""Users"" AS u ON m.""UserId"" = u.""Id""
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

public class JsonTaskListTypeHandler : SqlMapper.TypeHandler<List<ProcessingTaskDto>>
{
    public override List<ProcessingTaskDto> Parse(object value)
    {
        if (value == null || value is not string json || string.IsNullOrWhiteSpace(json))
            return new List<ProcessingTaskDto>();
        return JsonSerializer.Deserialize<List<ProcessingTaskDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
               ?? new List<ProcessingTaskDto>();
    }
    public override void SetValue(IDbDataParameter parameter, List<ProcessingTaskDto> value)
    {
        parameter.Value = value is null || !value.Any()
            ? DBNull.Value
            : JsonSerializer.Serialize(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (parameter is NpgsqlParameter npgsqlParameter)
        {
            npgsqlParameter.NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Jsonb;
        }
    }
}

public class JsonStringListTypeHandler : SqlMapper.TypeHandler<List<string>>
{
    public override List<string> Parse(object value)
    {
        if (value == null || value is not string json || string.IsNullOrWhiteSpace(json))
            return new List<string>();

        // CORRIGIDO: O erro de digitação "PropertyNameCaseInstextvariable" foi corrigido para "PropertyNameCaseInsensitive"
        return JsonSerializer.Deserialize<List<string>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
               ?? new List<string>();
    }
    public override void SetValue(IDbDataParameter parameter, List<string> value)
    {
        parameter.Value = (value is null || !value.Any())
            ? DBNull.Value
            : JsonSerializer.Serialize(value, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (parameter is NpgsqlParameter npgsqlParameter)
        {
            npgsqlParameter.NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Jsonb;
        }
    }
}