using System.Text.Json.Serialization;
using System.Text.Json;

namespace weather.DAL.Converters
{
    namespace weather.Converters
    {
        public class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
        {
            private readonly string _format;
            public TimeOnlyJsonConverter(string format = "HH:mm")
            {
                _format = format;
            }

            public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
                => TimeOnly.Parse(reader.GetString());

            public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
                => writer.WriteStringValue(value.ToString(_format));
        }
    }

}
