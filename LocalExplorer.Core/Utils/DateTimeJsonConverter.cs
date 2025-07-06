using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace LocalExplorer.Core.Utils
{
	public class DateTimeJsonConverter : JsonConverter<DateTime>
	{
        private static readonly string[] AcceptedFormats = new[] { "dd-MM-yyyy", "yyyy-MM-dd" };
        private const string OutputFormat = "dd-MM-yyyy";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            if (DateTime.TryParseExact(str, AcceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;

            throw new JsonException($"Không thể parse '{str}' thành DateTime theo định dạng dd-MM-yyyy hoặc yyyy-MM-dd");
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(OutputFormat));
        }
    }
}
