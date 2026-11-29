using System.Collections.Concurrent;
using System.Text.Json.Serialization;

namespace Didyar.Domain.DTOs.Bale;

public class BaleUpdate
{
	[JsonPropertyName("update_id")]
	public long UpdateId { get; set; }

	[JsonPropertyName("message")]
	public BaleMessage? Message { get; set; }

	[JsonPropertyName("callback_query")]
	public BaleCallbackQuery? CallbackQuery { get; set; }
}

public class BaleMessage
{
	[JsonPropertyName("from")]
	public BaleUser? From { get; set; }

	[JsonPropertyName("chat")]
	public BaleChat? Chat { get; set; }

	[JsonPropertyName("text")]
	public string? Text { get; set; }
}

public class BaleUser
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("first_name")]
	public string? FirstName { get; set; }
}

public class BaleChat
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("type")]
	public string? Type { get; set; }
}

public class BaleCallbackQuery
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("message")]
	public BaleMessage? Message { get; set; }

	[JsonPropertyName("data")]
	public string? Data { get; set; }
}

public class BaleUserSession
{
	public BaleUserState State { get; set; }

	public string? Mobile { get; set; }

	public string? OtpHash { get; set; }

	public DateTime OtpExpiry { get; set; }

	public int Attempts { get; set; }
}

public enum BaleUserState
{
	None = 0,
	WaitingForMobile = 1,
	WaitingForOtp = 2
}

public static class BaleSessions
{
	public static ConcurrentDictionary<long, BaleUserSession> Users { get; } = new();
}
