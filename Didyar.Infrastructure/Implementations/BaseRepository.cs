using Didyar.Application.Repositories;
using Didyar.Application.Utils;
using Didyar.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Didyar.Infrastructure.Implementations;

public class BaseRepository<T> : IBaseRepository<T> where T : class
{
	public DbSet<T> Entities { get; }

	protected readonly DatabaseContext Context;
	public virtual IQueryable<T> Table
	{
		get
		{
			return Entities;
		}
	}
	public virtual IQueryable<T> TableNoTracking
	{
		get
		{
			return Entities.AsNoTracking();
		}
	}
	public BaseRepository(DatabaseContext context)
	{
		Context = context ?? throw new ArgumentNullException(nameof(context));
		Entities = context.Set<T>();
	}

	public virtual List<T> GetAll()
	{
		var result = Entities.ToList();
		return result;
	}

	#region Async Method
	public virtual async ValueTask<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
	{
		var result = await Entities.ToListAsync(cancellationToken);
		return result;
	}
	public virtual async ValueTask<T?> GetByIdAsync(CancellationToken cancellationToken, params object[] ids)
	{
		var result = await Entities.FindAsync(ids, cancellationToken);
		if (result != null)
			Context.Entry(result).State = EntityState.Detached;
		return result;
	}
	public virtual async ValueTask AddAsync(T entity, CancellationToken cancellationToken, bool saveNow = true)
	{

		Assert.NotNull(entity, nameof(entity));
		await Entities.AddAsync(entity, cancellationToken).ConfigureAwait(false);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	public virtual async ValueTask AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		await Entities.AddRangeAsync(entities, cancellationToken).ConfigureAwait(false);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
	}
	public virtual async ValueTask UpdateAsync(T entity, CancellationToken cancellationToken, bool saveNow = true, bool clearChangeTracker = true)
	{
		if(clearChangeTracker)
			Context.ChangeTracker.Clear();

		Assert.NotNull(entity, nameof(entity));
		Entities.Update(entity);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken);
	}
	public virtual async ValueTask UpdateRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		Entities.UpdateRange(entities);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken);
	}
	public virtual async ValueTask DeleteAsync(T entity, CancellationToken cancellationToken, bool saveNow = true)
	{
		Assert.NotNull(entity, nameof(entity));
		Entities.Remove(entity);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken);
	}
	public virtual async ValueTask DeleteRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		Entities.RemoveRange(entities);
		if (saveNow)
			await Context.SaveChangesAsync(cancellationToken);
	}
	#endregion

	#region Sync Methods
	public virtual T GetById(params object[] ids)
	{
		return Entities.Find(ids);
	}
	public virtual void Add(T entity, bool saveNow = true)
	{
		Assert.NotNull(entity, nameof(entity));
		Entities.Add(entity);
		if (saveNow)
			Context.SaveChanges();
	}
	public virtual void AddRange(IEnumerable<T> entities, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		Entities.AddRange(entities);
		if (saveNow)
			Context.SaveChanges();
	}
	public virtual void Update(T entity, bool saveNow = true)
	{
		Assert.NotNull(entity, nameof(entity));
		Entities.Update(entity);
		Context.SaveChanges();
	}
	public virtual void UpdateRange(IEnumerable<T> entities, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		Entities.UpdateRange(entities);
		if (saveNow)
			Context.SaveChanges();
	}
	public virtual void Delete(T entity, bool saveNow = true)
	{
		Assert.NotNull(entity, nameof(entity));
		Entities.Remove(entity);
		if (saveNow)
			Context.SaveChanges();
	}
	public virtual void DeleteRange(IEnumerable<T> entities, bool saveNow = true)
	{
		Assert.NotNull(entities, nameof(entities));
		Entities.RemoveRange(entities);
		if (saveNow)
			Context.SaveChanges();
	}
	#endregion

	#region Attach & Detach
	public virtual void Detach(T entity)
	{
		Assert.NotNull(entity, nameof(entity));
		var entry = Context.Entry(entity);
		if (entry != null)
			entry.State = EntityState.Detached;
	}
	public virtual void Attach(T entity)
	{
		Assert.NotNull(entity, nameof(entity));
		if (Context.Entry(entity).State == EntityState.Detached)
			Entities.Attach(entity);
	}
	#endregion

	#region Explicit Loading
	public virtual async ValueTask LoadCollectionAsync<TProperty>(T entity, Expression<Func<T, IEnumerable<TProperty>>> collectionProperty, CancellationToken cancellationToken)
		where TProperty : class
	{
		Attach(entity);

		var collection = Context.Entry(entity).Collection(collectionProperty);
		if (!collection.IsLoaded)
			await collection.LoadAsync(cancellationToken).ConfigureAwait(false);
	}
	public virtual void LoadCollection<TProperty>(T entity, Expression<Func<T, IEnumerable<TProperty>>> collectionProperty)
		where TProperty : class
	{
		Attach(entity);
		var collection = Context.Entry(entity).Collection(collectionProperty);
		if (!collection.IsLoaded)
			collection.Load();
	}
	public virtual async ValueTask LoadReferenceAsync<TProperty>(T entity, Expression<Func<T, TProperty>> referenceProperty, CancellationToken cancellationToken)
		where TProperty : class
	{
		Attach(entity);
		var reference = Context.Entry(entity).Reference(referenceProperty);
		if (!reference.IsLoaded)
			await reference.LoadAsync(cancellationToken).ConfigureAwait(false);
	}
	public virtual void LoadReference<TProperty>(T entity, Expression<Func<T, TProperty>> referenceProperty)
		where TProperty : class
	{
		Attach(entity);
		var reference = Context.Entry(entity).Reference(referenceProperty);
		if (!reference.IsLoaded)
			reference.Load();
	}
	#endregion
}