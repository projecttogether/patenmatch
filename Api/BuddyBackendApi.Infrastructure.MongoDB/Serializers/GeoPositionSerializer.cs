using BuddyBackendApi.DomainModel;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver.GeoJsonObjectModel;

namespace BuddyBackendApi.Infrastructure.MongoDB.Serializers;

/**
 * Custom serializer that maps a MongoDB GeoJSON between our own GeoPosition class
 */
public class GeoPositionSerializer : SerializerBase<GeoPosition>
{
    private readonly IBsonSerializer<GeoJsonPoint<GeoJson2DGeographicCoordinates>> _serializer
        = BsonSerializer.SerializerRegistry.GetSerializer<GeoJsonPoint<GeoJson2DGeographicCoordinates>>();

    public override GeoPosition Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var geoJson = _serializer.Deserialize(context, args);
        return new GeoPosition(geoJson.Coordinates.Latitude, geoJson.Coordinates.Longitude);
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, GeoPosition value)
    {
        var geoJson = new GeoJsonPoint<GeoJson2DGeographicCoordinates>(
            new GeoJson2DGeographicCoordinates(value.Longitude, value.Latitude));

        _serializer.Serialize(context, args, geoJson);
    }
}
