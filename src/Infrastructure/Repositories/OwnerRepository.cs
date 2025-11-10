using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.MongoModels;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly IMongoCollection<OwnerDocument> _collection;

    public OwnerRepository(IConfiguration configuration)
    {
        var client = new MongoClient(configuration["MongoSettings:ConnectionString"]);
        var database = client.GetDatabase(configuration["MongoSettings:DatabaseName"]);
        _collection = database.GetCollection<OwnerDocument>("Owners");
    }

    public async Task<List<Owner>> GetAllAsync()
    {
        var docs = await _collection.Find(_ => true).ToListAsync();
        return docs.Select(d => d.ToDomain()).ToList();
    }

    public async Task<Owner?> GetByIdAsync(string id)
    {
        var doc = await _collection.Find(d => d.IdOwner == id).FirstOrDefaultAsync();
        return doc?.ToDomain();
    }

    public async Task CreateAsync(Owner owner)
    {
        var doc = OwnerDocument.FromDomain(owner);
        await _collection.InsertOneAsync(doc);
        owner.IdOwner = doc.IdOwner;
    }


    public async Task UpdateAsync(string id, Owner owner)
    {
        var doc = OwnerDocument.FromDomain(owner);
        await _collection.ReplaceOneAsync(o => o.IdOwner == id, doc);
    }

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(o => o.IdOwner == id);
}
