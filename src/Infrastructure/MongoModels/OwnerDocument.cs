using Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.MongoModels;

public class OwnerDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdOwner { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Photo { get; set; } = string.Empty;
    public DateTime Birthday { get; set; }

    public static OwnerDocument FromDomain(Owner o) => new()
    {
        IdOwner = o.IdOwner,
        Name = o.Name,
        Address = o.Address,
        Photo = o.Photo,
        Birthday = o.Birthday
    };

    public Owner ToDomain() => new()
    {
        IdOwner = IdOwner,
        Name = Name,
        Address = Address,
        Photo = Photo,
        Birthday = Birthday
    };
}
