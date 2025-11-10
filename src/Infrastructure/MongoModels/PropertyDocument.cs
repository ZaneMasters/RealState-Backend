using Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.MongoModels;

public class PropertyDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdProperty { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }
    public string IdOwner { get; set; } = string.Empty;

    public static PropertyDocument FromDomain(Property p) => new()
    {
        IdProperty = p.IdProperty,
        Name = p.Name,
        Address = p.Address,
        Price = p.Price,
        CodeInternal = p.CodeInternal,
        Year = p.Year,
        IdOwner = p.IdOwner
    };

    public Property ToDomain() => new()
    {
        IdProperty = IdProperty,
        Name = Name,
        Address = Address,
        Price = Price,
        CodeInternal = CodeInternal,
        Year = Year,
        IdOwner = IdOwner
    };
}
