using Newtonsoft.Json;
using System;
using UnityEngine;
/// <summary>
/// 使Json.Net可以正确序列化或反序列化Unity中的Vector数据
/// </summary>
namespace GameDemo
{
public class VectorConverter : JsonConverter
{
    public VectorConverter() { }
    public VectorConverter(int digital)
    {
        customDigital = true;
        this.digital = digital;
    }

    public bool customDigital = false;
    public int digital = 0;
    public override bool CanRead => true;
    public override bool CanWrite => true;
    public override bool CanConvert(Type objectType)
    {
        return typeof(Vector2) == objectType ||
        typeof(Vector2Int) == objectType ||
        typeof(Vector3) == objectType ||
        typeof(Vector3Int) == objectType ||
        typeof(Vector4) == objectType;
    }
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var value = Newtonsoft.Json.Linq.JObject.Load(reader);
        if (objectType == typeof(Vector2Int)) return new Vector2Int((int?)value["x"] ?? 0, (int?)value["y"] ?? 0);
        if (objectType == typeof(Vector3Int)) return new Vector3Int((int?)value["x"] ?? 0, (int?)value["y"] ?? 0, (int?)value["z"] ?? 0);
        var x = (float?)value["x"] ?? 0f;
        var y = (float?)value["y"] ?? 0f;
        if (objectType == typeof(Vector2)) return new Vector2(x, y);
        var z = (float?)value["z"] ?? 0f;
        if (objectType == typeof(Vector3)) return new Vector3(x, y, z);
        if (objectType == typeof(Vector4)) return new Vector4(x, y, z, (float?)value["w"] ?? 0f);
        throw new JsonSerializationException("Unsupported vector type: " + objectType);
    }
    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        double p = Math.Pow(10, digital);
        switch (value)
        {
            case Vector2 v:
                writer.WritePropertyName("x");
                if (customDigital) writer.WriteValue(Math.Floor(v.x * p) / p);
                else writer.WriteValue(v.x);

                writer.WritePropertyName("y");
                if (customDigital) writer.WriteValue(Math.Floor(v.y * p) / p);
                else writer.WriteValue(v.y);
                break;
            case Vector2Int v:
                writer.WritePropertyName("x");
                writer.WriteValue(v.x);
                writer.WritePropertyName("y");
                writer.WriteValue(v.y);
                break;
            case Vector3 v:
                writer.WritePropertyName("x");
                if (customDigital) writer.WriteValue(Math.Floor(v.x * p) / p);
                else writer.WriteValue(v.x);

                writer.WritePropertyName("y");
                if (customDigital) writer.WriteValue(Math.Floor(v.y * p) / p);
                else writer.WriteValue(v.y);

                writer.WritePropertyName("z");
                if (customDigital) writer.WriteValue(Math.Floor(v.z * p) / p);
                else writer.WriteValue(v.z);
                break;
            case Vector3Int v:
                writer.WritePropertyName("x");
                writer.WriteValue(v.x);
                writer.WritePropertyName("y");
                writer.WriteValue(v.y);
                writer.WritePropertyName("z");
                writer.WriteValue(v.z);
                break;
            case Vector4 v:
                writer.WritePropertyName("x");
                if (customDigital) writer.WriteValue(Math.Floor(v.x * p) / p);
                else writer.WriteValue(v.x);

                writer.WritePropertyName("y");
                if (customDigital) writer.WriteValue(Math.Floor(v.y * p) / p);
                else writer.WriteValue(v.y);

                writer.WritePropertyName("z");
                if (customDigital) writer.WriteValue(Math.Floor(v.z * p) / p);
                else writer.WriteValue(v.z);

                writer.WritePropertyName("w");
                if (customDigital) writer.WriteValue(Math.Floor(v.w * p) / p);
                else writer.WriteValue(v.w);
                break;
            default:
                throw new Exception("Unexpected Error Occurred");
        }
        writer.WriteEndObject();
    }
}

}

