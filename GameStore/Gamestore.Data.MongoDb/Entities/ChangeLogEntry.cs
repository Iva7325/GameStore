using MongoDB.Bson;

namespace GameStore.Data.MongoDb.Entities;
public class ChangeLogEntry
{
    public ObjectId Id { get; set; }

    public DateTime Timestamp { get; set; }

    public string Action { get; set; } = null!; // e.g., "Create", "Update", "Delete"

    public string EntityType { get; set; } = null!;

    public string? OldVersion { get; set; } // Serialized JSON

    public string? NewVersion { get; set; } // Serialized JSON
}