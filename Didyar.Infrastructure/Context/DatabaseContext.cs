using Didyar.Application.Services.Interfaces;
using Didyar.Domain.Entities.Core;
using Didyar.Domain.Entities.Data;
using Didyar.Domain.Entities.Events;
using Didyar.Domain.Entities.Identity;
using Didyar.Domain.Entities.Module;
using Didyar.Domain.Entities.System;
using Didyar.Domain.Entities.Tozin;
using Didyar.Domain.Enums;
using Didyar.Infrastructure.ExtensionMethods;
using Didyar.Infrastructure.Helpers;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Didyar.Infrastructure.Context;

public class DatabaseContext : IdentityDbContext<User, Role, Guid>
{
	public DatabaseContext(DbContextOptions options) : base(options)
	{
	}

	public DbSet<Camera> Cameras { get; set; }
	public DbSet<CameraRegion> CameraRegions { get; set; }
	public DbSet<Domain.Entities.Core.Object> Objects { get; set; }
	public DbSet<Plaque> Plaques { get; set; }
	public DbSet<PlaqueDetection> PlaqueDetections { get; set; }
	public DbSet<FaceRecognition> FaceRecognitions { get; set; }
	public DbSet<Vehicle> Vehicles { get; set; }
	public DbSet<Gate> Gates { get; set; }
	public DbSet<Company> Companies { get; set; }
	public DbSet<Person> Persons { get; set; }
	public DbSet<PersonPhoto> PersonPhotos { get; set; }
	public DbSet<Menu> Menus { get; set; }
	public DbSet<MenuAction> MenuActions { get; set; }
	public DbSet<RolePermission> RolePermissions { get; set; }
	public DbSet<Setting> Settings { get; set; }
	public DbSet<Province> Provinces { get; set; }
	public DbSet<PlaqueType> PlaqueTypes { get; set; }
	public DbSet<BasicDataType> BasicDataTypes { get; set; }
	public DbSet<BasicData> BasicDatas { get; set; }
	public DbSet<Group> Groups { get; set; }
	public DbSet<GroupItem> GroupItems { get; set; }
	public DbSet<UserPermission> UserPermissions { get; set; }
	public DbSet<Alert> Alerts { get; set; }
	public DbSet<Department> Departments { get; set; }
	public DbSet<Shift> Shifts { get; set; }
	public DbSet<CameraLog> CameraLogs { get; set; }
	public DbSet<Software> Softwares { get; set; }
	public DbSet<SmsTemplate> SmsTemplates { get; set; }
	public DbSet<SmsSystemVariable> SmsSystemVariables { get; set; }
	public DbSet<Station> Stations { get; set; }
	public DbSet<Domain.Entities.Tozin.VehicleType> VehicleTypes { get; set; }
	public DbSet<Weighing> Weighings { get; set; }
	public DbSet<WeighingPass> WeighingPasses { get; set; }

	protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
	{
		base.ConfigureConventions(configurationBuilder);

		configurationBuilder.Properties<DateTime>()
							.HaveColumnType("datetime");
	}

	protected override void OnModelCreating(ModelBuilder builder)
	{
		base.OnModelCreating(builder);

		builder.AddDeleteBehavior();

		builder.AddQueryFilter();

		// !! Should Be After base.OnModelCreating(builder)
		if (Database.IsSqlServer())
		{
			// Add Persian_100_CI_AI Collation
			builder.AddCollation();
			// Apply Configurations From Assembly Automatically
			builder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
		}

		builder
		.HasDbFunction(
			typeof(SqlFunctions)
				.GetMethod(nameof(SqlFunctions.CalculatePlaqueDiff))!
		)
		.HasName("CalculatePlaqueDiff")
		.HasSchema("dbo");

		builder.HasSequence<long>("WeighingServerVersion", "Tozin")
			.StartsAt(1)
			.IncrementsBy(1);
	}

	public override int SaveChanges()
	{
		// Fix String Properties In Modified Entities For Persian Characters
		ChangeTracker.FixStringProperties();

		// Set Default Properties For Modified Entities
		ChangeTracker.SetDefaultProperties();

		return base.SaveChanges();
	}

	public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
	{
		// Fix String Properties In Modified Entities For Persian Characters
		ChangeTracker.FixStringProperties();

		// Set Default Properties For Modified Entities
		ChangeTracker.SetDefaultProperties();

		return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
	}

	public override int SaveChanges(bool acceptAllChangesOnSuccess)
	{
		// Fix String Properties In Modified Entities For Persian Characters
		ChangeTracker.FixStringProperties();

		// Set Default Properties For Modified Entities
		ChangeTracker.SetDefaultProperties();

		return base.SaveChanges(acceptAllChangesOnSuccess);
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		// Fix String Properties In Modified Entities For Persian Characters
		ChangeTracker.FixStringProperties();

		// Set Default Properties For Modified Entities
		ChangeTracker.SetDefaultProperties();

		return base.SaveChangesAsync(cancellationToken);
	}
}
