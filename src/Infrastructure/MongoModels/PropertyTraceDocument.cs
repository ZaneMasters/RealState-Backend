using Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.MongoModels;

public class PropertyTraceDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdPropertyTrace { get; set; } = string.Empty;

    public DateTime DateSale { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string IdProperty { get; set; } = string.Empty;

    public static PropertyTraceDocument FromDomain(PropertyTrace trace) => new()
    {
        IdPropertyTrace = trace.IdPropertyTrace,
        DateSale = trace.DateSale,
        Name = trace.Name,
        Value = trace.Value,
        Tax = trace.Tax,
        IdProperty = trace.IdProperty
    };

    public PropertyTrace ToDomain() => new()
    {
        IdPropertyTrace = IdPropertyTrace,
        DateSale = DateSale,
        Name = Name,
        Value = Value,
        Tax = Tax,
        IdProperty = IdProperty
    };
}
