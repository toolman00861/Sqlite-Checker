using SqliteChecker.Models;

namespace SqliteChecker.Services;

public interface ISqliteService
{
    Task<bool> CanOpenAsync(string filePath, CancellationToken ct = default);
    Task<IReadOnlyList<TableInfo>> GetTablesAsync(string filePath, CancellationToken ct = default);
}