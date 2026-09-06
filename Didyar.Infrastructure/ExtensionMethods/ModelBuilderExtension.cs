using Didyar.Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Didyar.Infrastructure.ExtensionMethods;

public static class ModelBuilderExtension
{
	public static void AddCollation(this ModelBuilder modelBuilder)
	{
		modelBuilder.UseCollation("Persian_100_CI_AI");
	}

	public static void AddQueryFilter(this ModelBuilder modelBuilder)
	{
		Expression<Func<BaseEntity, bool>> filterExpr = bm => !bm.IsDeleted;
		foreach (var mutableEntityType in modelBuilder.Model.GetEntityTypes())
		{
			if (mutableEntityType.ClrType.IsAssignableTo(typeof(BaseEntity)))
			{
				var parameter = Expression.Parameter(mutableEntityType.ClrType);
				var body = ReplacingExpressionVisitor.Replace(filterExpr.Parameters.First(), parameter, filterExpr.Body);
				var lambdaExpression = Expression.Lambda(body, parameter);

				mutableEntityType.SetQueryFilter(lambdaExpression);
			}
		}
	}

	public static void AddDeleteBehavior(this ModelBuilder modelBuilder)
	{
		foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
		{
			relationship.DeleteBehavior = DeleteBehavior.Restrict;
		}
	}
}