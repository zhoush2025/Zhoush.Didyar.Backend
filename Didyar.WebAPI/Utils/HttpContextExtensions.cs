namespace Didyar.WebAPI.Utils;

public static class HttpContextExtensions
{
	public static string GetName(this HttpContext context)
	{
		if (context.Items.Any(x => x.Key == "Name"))
		{
			string name = context.Items["Name"].ToString();

			return name;
		}

		return "";
	}

	public static Guid GetUserId(this HttpContext context)
	{
		if (context.Items.Any(x => x.Key == "UserId"))
		{
			Guid userId = Guid.Parse(context.Items["UserId"].ToString());

			return userId;
		}

		return Guid.Empty;
	}

	public static Guid GetCompanyId(this HttpContext context)
	{
		//return Guid.Parse("7C9E41B7-7B5F-462C-8075-80A4AAE3612B");
		try
		{
			Guid companyId = Guid.Parse(context.Request.Headers.FirstOrDefault(x => x.Key.ToLower() == "companyid").Value);

			return companyId;
		}
		catch
		{
			return Guid.Empty;
		}
	}

	public static List<Guid>? GetGroupIds(this HttpContext context)
	{
		try
		{
			string groupIdsString = context.Request.Headers.FirstOrDefault(x => x.Key.ToLower() == "groupids").Value;
			
			if (!string.IsNullOrEmpty(groupIdsString))
			{
				var groupIds = groupIdsString.Split(',').Select(x => Guid.Parse(x)).ToList();

				return groupIds;
			}

			return null;
		}
		catch
		{
			return null;
		}
	}
}
