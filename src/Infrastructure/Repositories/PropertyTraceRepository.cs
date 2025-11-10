using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.MongoModels;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Infrastructure.Repositories;

public class PropertyTraceRepository : IPropertyTraceRepository
{
    private readonly IMongoCollection<PropertyTraceDocument> _collection;

    public PropertyTraceRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoSettings:ConnectionString"]);
        var database = client.GetDatabase(configuration["MongoSettings:DatabaseName"]);
        _collection = database.GetCollection<PropertyTraceDocument>("PropertyTraces");
    }

    public async Task<List<PropertyTrace>> GetByPropertyAsync(string propertyId)
    {
        var docs = await _collection.Find(t => t.IdProperty == propertyId).ToListAsync();
        return docs.Select(d => d.ToDomain()).ToList();
    }

    public async Task CreateAsync(PropertyTrace trace) =>
        await _collection.InsertOneAsync(PropertyTraceDocument.FromDomain(trace));
}
