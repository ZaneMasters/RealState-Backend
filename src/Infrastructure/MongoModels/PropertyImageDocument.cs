using Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Infrastructure.MongoModels;

public class PropertyImageDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdPropertyImage { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string IdProperty { get; set; } = string.Empty;

    public string File { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;

    public static PropertyImageDocument FromDomain(PropertyImage img) => new()
    {
        IdPropertyImage = img.IdPropertyImage,
        IdProperty = img.IdProperty,
        File = img.File,
        Enabled = img.Enabled
    };

    public PropertyImage ToDomain() => new()
    {
        IdPropertyImage = IdPropertyImage,
        IdProperty = IdProperty,
        File = File,
        Enabled = Enabled
    };
}
