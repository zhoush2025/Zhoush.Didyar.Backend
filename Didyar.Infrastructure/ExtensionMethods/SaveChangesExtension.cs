using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Didyar.Infrastructure.ExtensionMethods;

public static class SaveChangesExtension
{
	public static ChangeTracker SetDefaultProperties(this ChangeTracker changeTracker)
	{
		var modifiedEntities = changeTracker.Entries()
			.Where(x => x.State == EntityState.Deleted ||
				   x.State == EntityState.Added ||
				   x.State == EntityState.Modified);

		foreach (var entity in modifiedEntities)
		{
			if (entity.Entity == null)
				continue;

			var entityType = entity.Context.Model.FindEntityType(entity.Entity.GetType());

			if(entityType != null)
			{
				var registerDateTimeProperty = entityType.FindProperty("InsertDateTime");
				var updateDateTimeProperty = entityType.FindProperty("UpdateDateTime");
				var deleteDateTimeProperty = entityType.FindProperty("DeleteDateTime");
				var isDeletedProperty = entityType.FindProperty("IsDeleted");

				switch (entity.State)
				{
					case EntityState.Deleted:
						if (deleteDateTimeProperty == null || isDeletedProperty == null)
							break;
						entity.Property("DeleteDateTime").CurrentValue = DateTime.Now;
						entity.Property("IsDeleted").CurrentValue = true;
						entity.State = EntityState.Modified;
						break;
					case EntityState.Modified:
						if (updateDateTimeProperty == null)
							break;
						entity.Property("UpdateDateTime").CurrentValue = DateTime.Now;
						break;
					case EntityState.Added:
						if (registerDateTimeProperty == null)
							break;
						entity.Property("InsertDateTime").CurrentValue = DateTime.Now;
						break;
				}
			}
		}

		return changeTracker;
	}

	public static ChangeTracker FixStringProperties(this ChangeTracker changeTracker)
	{
		var changedEntities = changeTracker.Entries()
			.Where(x => x.State == EntityState.Added || x.State == EntityState.Modified);
		foreach (var item in changedEntities)
		{
			if (item.Entity == null)
				continue;

			var properties = item.Entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
				.Where(p => p.CanRead && p.CanWrite && p.PropertyType == typeof(string));

			foreach (var property in properties)
			{
				var propName = property.Name;
				var val = (string)property.GetValue(item.Entity, null);

				if (val.HasValue())
				{
					var newVal = val.Fa2En().FixPersianChars();
					if (newVal == val)
						continue;
					property.SetValue(item.Entity, newVal, null);
				}
			}
		}

		return changeTracker;
	}
}
