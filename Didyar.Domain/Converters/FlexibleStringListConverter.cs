using System.Text.Json;
using System.Text.Json.Serialization;

namespace Didyar.Domain.Converters;

public class FlexibleStringListConverter : JsonConverter<List<string>>
{
	public override List<string> Read(
		ref Utf8JsonReader reader,
		Type typeToConvert,
		JsonSerializerOptions options)
	{
		var result = new List<string>();

		if (reader.TokenType != JsonTokenType.StartArray)
			throw new JsonException("Expected an array.");

		while (reader.Read())
		{
			if (reader.TokenType == JsonTokenType.EndArray)
				return result;

			if (reader.TokenType == JsonTokenType.String)
				result.Add(reader.GetString()!);

			else if (reader.TokenType == JsonTokenType.Number)
				result.Add(reader.GetInt64().ToString());

			else
				throw new JsonException("Invalid ItemId value.");
		}

		throw new JsonException("Unexpected end of array.");
	}

	public override void Write(
		Utf8JsonWriter writer,
		List<string> value,
		JsonSerializerOptions options)
	{
		writer.WriteStartArray();

		foreach (var item in value)
			writer.WriteStringValue(item);

		writer.WriteEndArray();
	}
}
