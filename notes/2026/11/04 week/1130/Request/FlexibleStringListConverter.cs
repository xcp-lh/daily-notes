using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenAuth.App.Request
{
    public class FlexibleStringListConverter : JsonConverter<List<string>>
    {
        public override List<string> ReadJson(JsonReader reader, Type objectType,
                                              List<string> existingValue, bool hasExistingValue,
                                              JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                // 如果是字符串 "AA,BB"
                var value = (reader.Value?.ToString() ?? "");
                return value.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            else if (reader.TokenType == JsonToken.StartArray)
            {
                // 如果是数组 ["AA","BB"]
                JArray array = JArray.Load(reader);
                return array.ToObject<List<string>>();
            }

            return new List<string>();
        }

        public override void WriteJson(JsonWriter writer, List<string> value, JsonSerializer serializer)
        {
            // 输出时始终写成数组
            serializer.Serialize(writer, value);
        }
    }
}