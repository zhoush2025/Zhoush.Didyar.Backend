namespace Didyar.Infrastructure.SeedData;

public static class DataSeeder
{
	public static async Task SeedData(IServiceProvider serviceProvider)
	{
		await IdentitySeeder.SeedData(serviceProvider);
	}
}
