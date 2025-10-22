using Microsoft.Data.Sqlite;
using SqliteChecker.Models;

namespace SqliteChecker.Services;

public class SqliteService : ISqliteService
{
    public async Task<bool> CanOpenAsync(string filePath, CancellationToken ct = default)
    {
        try
        {
            await using var conn = new SqliteConnection($"Data Source={filePath};Mode=ReadOnly");
            await conn.OpenAsync(ct);
            await conn.CloseAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<TableInfo>> GetTablesAsync(string filePath, CancellationToken ct = default)
    {
        var results = new List<TableInfo>();
        await using var conn = new SqliteConnection($"Data Source={filePath};Mode=ReadOnly");
        await conn.OpenAsync(ct);

        const string sql = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name";
        await using var cmd = new SqliteCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var name = reader.GetString(0);
            results.Add(new TableInfo { Name = name });
        }

        await conn.CloseAsync();
        return results;
    }
}