using Didyar.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Didyar.Infrastructure.SeedData;

public static class IdentitySeeder
{
	public static async Task SeedData(IServiceProvider serviceProvider)
	{
		using var scope = serviceProvider.CreateScope();
		var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<Role>>();
		var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

		await SeedRolesAsync(roleManager);
		await SeedAdminUserAsync(userManager);
	}

	private static async Task SeedRolesAsync(RoleManager<Role> roleManager)
	{
		List<Role> roles = new List<Role>();

		Role powerUserRole = new Role()
		{
			Name = "پاور یوزر",
			IsDeleted = false,
			InsertDateTime = DateTime.Now,
			NormalizedName = "POWERUSER",
		};
		roles.Add(powerUserRole);

		Role adminRole = new Role()
		{
			Name = "مدیر سیستم",
			IsDeleted = false,
			InsertDateTime = DateTime.Now,
			NormalizedName = "ADMIN",
		};
		roles.Add(adminRole);

		Role userRole = new Role()
		{
			Name = "کاربر",
			IsDeleted = false,
			InsertDateTime = DateTime.Now,
			NormalizedName = "USER",
		};
		roles.Add(userRole);


		foreach (var role in roles)
		{
			if (!await roleManager.RoleExistsAsync(role.Name))
			{
				await roleManager.CreateAsync(role);
			}
		}
	}

	private static async Task SeedAdminUserAsync(UserManager<User> userManager)
	{
		var adminUser = await userManager.FindByNameAsync("admin@gmail.com");
		if (adminUser == null)
		{
			var user = new User
			{
				UserName = "admin",
				Email = "admin@gmail.com",
				EmailConfirmed = true,
				PhoneNumber = "09924920696",
				PhoneNumberConfirmed = true,
				LockoutEnabled = false,
				Person = new Person()
				{
					FirstName = "مدیر",
					LastName = "سیستم"
				}
			};

			try
			{
				var result = await userManager.CreateAsync(user, "Didyar!@#123");
				if (result.Succeeded)
				{
					await userManager.AddToRoleAsync(user, "PowerUser");
				}
			}
			catch (Exception ex)
			{
				string s = ex.ToString();

			}
		}
	}
}
