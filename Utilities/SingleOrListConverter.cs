using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CME.Utilities
{
    public class SingleOrListConverter<T> : JsonConverter<List<T>>
    {
        public override List<T>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var list = new List<T>();
                using var doc = JsonDocument.ParseValue(ref reader);
                foreach (var element in doc.RootElement.EnumerateArray())
                {
                    var item = JsonSerializer.Deserialize<T>(element.GetRawText(), options);
                    if (item != null)
                        list.Add(item);
                }
                return list;
            }
            else
            {
                using var doc = JsonDocument.ParseValue(ref reader);
                var singleItem = JsonSerializer.Deserialize<T>(doc.RootElement.GetRawText(), options);
                return singleItem != null ? new List<T> { singleItem } : new List<T>();
            }
        }

        public override void Write(Utf8JsonWriter writer, List<T> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }
}
