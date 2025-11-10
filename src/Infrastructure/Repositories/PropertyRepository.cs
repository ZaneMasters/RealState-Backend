using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.MongoModels;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Infrastructure.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<PropertyDocument> _collection;

    public PropertyRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoSettings:ConnectionString"]);
        var database = client.GetDatabase(configuration["MongoSettings:DatabaseName"]);
        _collection = database.GetCollection<PropertyDocument>("Properties");
    }

    public async Task<List<Property>> GetAllAsync()
    {
        var docs = await _collection.Find(_ => true).ToListAsync();
        return docs.Select(d => d.ToDomain()).ToList();
    }

    public async Task<Property?> GetByIdAsync(string id)
    {
        var doc = await _collection.Find(x => x.IdProperty == id).FirstOrDefaultAsync();
        return doc?.ToDomain();
    }

    public async Task<List<Property>> FilterAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var filter = Builders<PropertyDocument>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(name))
            filter &= Builders<PropertyDocument>.Filter.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i"));
        if (!string.IsNullOrWhiteSpace(address))
            filter &= Builders<PropertyDocument>.Filter.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i"));
        if (minPrice.HasValue)
            filter &= Builders<PropertyDocument>.Filter.Gte(p => p.Price, minPrice.Value);
        if (maxPrice.HasValue)
            filter &= Builders<PropertyDocument>.Filter.Lte(p => p.Price, maxPrice.Value);

        var docs = await _collection.Find(filter).ToListAsync();
        return docs.Select(d => d.ToDomain()).ToList();
    }

    public async Task CreateAsync(Property property)
    {
        var doc = PropertyDocument.FromDomain(property);
        await _collection.InsertOneAsync(doc);
        property.IdProperty = doc.IdProperty;
    }

    public async Task UpdateAsync(string id, Property property)
    {
        var doc = PropertyDocument.FromDomain(property);
        await _collection.ReplaceOneAsync(p => p.IdProperty == id, doc);
    }

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(p => p.IdProperty == id);
}
