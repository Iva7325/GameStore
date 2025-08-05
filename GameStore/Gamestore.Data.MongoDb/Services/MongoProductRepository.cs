using MongoDB.Bson;
using MongoDB.Driver;

namespace GameStore.Data.MongoDb.Services;
public class MongoProductRepository(IMongoDatabase database)
{
    private readonly IMongoCollection<BsonDocument> _productCollection =
        database.GetCollection<BsonDocument>("products");

    public async Task<List<BsonDocument>> GetAllProducts(CancellationToken token = default)
    {
        var products = await _productCollection.Find(new BsonDocument()).ToListAsync(token);
        return products;
    }

    public async Task<BsonDocument?> GetProductById(int id, CancellationToken token = default)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("ProductID", id);

        var product = await _productCollection.Find(filter).FirstOrDefaultAsync(token);

        return product;
    }

    public async Task<BsonDocument?> GetProductByName(string name, CancellationToken token = default)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("ProductName", name);
        var product = await _productCollection.Find(filter).FirstOrDefaultAsync(token);
        return product;
    }

    public async Task<int> GetProductCountByName(string name, CancellationToken token = default)
    {
        int count;

        var product = await GetProductByName(name, token);

        count = product is null ? 0 : GetUnitsInStock(product);

        return count;
    }

    private static int GetUnitsInStock(BsonDocument product)
    {
        return product.Contains("UnitsInStock") ? product["UnitsInStock"]?.ToInt32() ?? 0 : 0;
    }
}
