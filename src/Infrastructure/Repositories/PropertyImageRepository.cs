using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.MongoModels;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Infrastructure.Repositories;

public class PropertyImageRepository : IPropertyImageRepository
{
    private readonly IMongoCollection<PropertyImageDocument> _collection;

    public PropertyImageRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoSettings:ConnectionString"]);
        var database = client.GetDatabase(configuration["MongoSettings:DatabaseName"]);
        _collection = database.GetCollection<PropertyImageDocument>("PropertyImages");
    }

    public async Task<List<PropertyImage>> GetByPropertyAsync(string propertyId)
    {
        var docs = await _collection.Find(i => i.IdProperty == propertyId).ToListAsync();
        return docs.Select(d => d.ToDomain()).ToList();
    }

    public async Task CreateAsync(PropertyImage image) =>
        await _collection.InsertOneAsync(PropertyImageDocument.FromDomain(image));

    public async Task UpdateAsync(string id, PropertyImage image)
    {
        var doc = PropertyImageDocument.FromDomain(image);
        await _collection.ReplaceOneAsync(i => i.IdPropertyImage == id, doc);
    }

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(i => i.IdPropertyImage == id);
}
