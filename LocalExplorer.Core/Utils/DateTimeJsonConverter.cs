using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace LocalExplorer.Core.Utils
{
	public class DateTimeJsonConverter : JsonConverter<DateTime>
	{
		private const string Format = "dd-MM-yyyy";

		public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			var str = reader.GetString();
			if (DateTime.TryParseExact(str, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
				return date;

			throw new JsonException($"Không thể parse '{str}' thành DateTime theo định dạng {Format}");
		}

		public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
		{
			writer.WriteStringValue(value.ToString(Format));
		}
	}
}
