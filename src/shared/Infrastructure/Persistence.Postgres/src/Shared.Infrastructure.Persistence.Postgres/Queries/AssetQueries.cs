using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Infrastructure.Persistence.Postgres.Queries;

public class AssetQueries
{
    private readonly string _connectionString;

    public AssetQueries(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public async Task<PagedResult<AssetDto>> GetAssetsByUserIdAsync(Guid userId, string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var whereClause = new StringBuilder(@"WHERE m.""UserId"" = @UserId");
        var queryParams = new DynamicParameters();

        queryParams.Add("@UserId", userId);
        queryParams.Add("@Offset", (pageNumber - 1) * pageSize);
        queryParams.Add("@Limit", pageSize);

        if (!string.IsNullOrWhiteSpace(searchTerm) && Guid.TryParse(searchTerm, out var assetId))
        {
            whereClause.Append(@" AND m.""Id"" = @AssetId");
            queryParams.Add("@AssetId", assetId);
        }
        else if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            whereClause.Append(@" AND m.""OriginalFileName"" ILIKE @SearchTerm");
            queryParams.Add("@SearchTerm", $"%{searchTerm}%");
        }

        var countSql = $@"
            SELECT COUNT(m.""Id"") 
            FROM ""MediaAssets"" AS m 
            INNER JOIN ""Users"" AS u ON m.""UserId"" = u.""Id"" 
            {whereClause}";

        var dataSql = $@"
            SELECT 
                m.""Id"", 
                m.""UserId"", 
                u.""Username"", 
                m.""OriginalFileName"", 
                m.""Status""::text AS ""Status"", 
                m.""CreatedAt"",
                p.""DesiredDistributionChannels"", 
                p.""Tasks""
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
}