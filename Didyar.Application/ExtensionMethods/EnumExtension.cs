using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Didyar.Application.ExtensionMethods;

public static class EnumExtensions
{
	public static string ToDisplayName(this Enum enumValue)
	{
		if (enumValue == null)
			return string.Empty;

		var displayAttribute = enumValue.GetType()
			.GetMember(enumValue.ToString())
			.FirstOrDefault()?
			.GetCustomAttribute<DisplayAttribute>();

		return displayAttribute?.Name ?? enumValue.ToString();
	}

	public static int ToValue(this Enum enumValue)
	{
		int value = (int)(object)enumValue;

		return value;
	}
}