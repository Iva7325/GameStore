using MongoDB.Bson;
using MongoDB.Driver;

namespace GameStore.Data.MongoDb.Services;

public class MongoShipperRepository(IMongoDatabase database)
{
    private readonly IMongoCollection<BsonDocument> _shippersCollection =
        database.GetCollection<BsonDocument>("shippers");

    public async Task<List<BsonDocument>> GetAllShippersAsync(CancellationToken token)
    {
        return await _shippersCollection.Find(FilterDefinition<BsonDocument>.Empty).ToListAsync(token);
    }
}
