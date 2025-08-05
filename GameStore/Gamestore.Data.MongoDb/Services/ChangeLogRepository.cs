using System.Text.Json;
using GameStore.Data.MongoDb.Entities;
using MongoDB.Driver;

namespace GameStore.Data.MongoDb.Services;
public class ChangeLogRepository(IMongoDatabase database)
{
    private readonly IMongoCollection<ChangeLogEntry> _logCollection = database.GetCollection<ChangeLogEntry>("ChangeLogs");

    public async Task LogChangeAsync(string action, string entityType, object? oldVersion, object? newVersion, CancellationToken token = default)
    {
        var logEntry = new ChangeLogEntry
        {
            Timestamp = DateTime.UtcNow,
            Action = action,
            EntityType = entityType,
            OldVersion = oldVersion is null ? null : JsonSerializer.Serialize(oldVersion),
            NewVersion = newVersion is null ? null : JsonSerializer.Serialize(newVersion),
        };

        await _logCollection.InsertOneAsync(logEntry, cancellationToken: token);
    }
}
