using LMOrders.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace LMOrders.Infrastructure.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private static bool _conventionsRegistered = false;

    public MongoDbContext(string connectionString, string databaseName)
    {
        if (!_conventionsRegistered)
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            _conventionsRegistered = true;
        }

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<ItemPedido> ItensPedido =>
        _database.GetCollection<ItemPedido>("ItensPedido");
}
