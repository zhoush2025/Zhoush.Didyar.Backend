using System.Text.Json.Serialization;
using System.Text.Json;

namespace Didyar.Tozin.WindowsApp.Helpers;

public static class JsonDefaults
{
	public static readonly JsonSerializerOptions Options = new()
	{
		PropertyNameCaseInsensitive = true,
		Converters = { new JsonStringEnumConverter() }
	};
}
