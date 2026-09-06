namespace Didyar.Domain.Entities.Shared;

public class AccessibleItemsResult
{
	/// <summary>
	/// آیا کاربر به همه آیتم‌ها دسترسی دارد؟
	/// مثل PowerUser
	/// </summary>
	public bool AccessToAll { get; set; }


	/// <summary>
	/// لیست آیتم‌هایی که دسترسی موردی دارند
	/// </summary>
	public List<Guid> ItemIds { get; set; } = new();
}
