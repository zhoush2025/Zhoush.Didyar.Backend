using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Didyar.Application.Repositories;

public interface IBaseRepository<T> where T : class
{
	DbSet<T> Entities { get; }
	IQueryable<T> Table { get; }
	IQueryable<T> TableNoTracking { get; }
	List<T> GetAll();
	ValueTask<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
	T GetById(params object[] ids);
	ValueTask<T?> GetByIdAsync(CancellationToken cancellationToken, params object[] ids);
	void Add(T entity, bool saveNow = true);
	ValueTask AddAsync(T entity, CancellationToken cancellationToken, bool saveNow = true);
	void AddRange(IEnumerable<T> entities, bool saveNow = true);
	ValueTask AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true);
	void Update(T entity, bool saveNow = true);
	ValueTask UpdateAsync(T entity, CancellationToken cancellationToken, bool saveNow = true, bool clearChangeTracker = true);
	void UpdateRange(IEnumerable<T> entities, bool saveNow = true);
	ValueTask UpdateRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true);
	void Delete(T entity, bool saveNow = true);
	ValueTask DeleteAsync(T entity, CancellationToken cancellationToken, bool saveNow = true);
	void DeleteRange(IEnumerable<T> entities, bool saveNow = true);
	ValueTask DeleteRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken, bool saveNow = true);
	void Attach(T entity);
	void Detach(T entity);
	void LoadCollection<TProperty>(T entity, Expression<Func<T, IEnumerable<TProperty>>> collectionProperty) where TProperty : class;
	ValueTask LoadCollectionAsync<TProperty>(T entity, Expression<Func<T, IEnumerable<TProperty>>> collectionProperty, CancellationToken cancellationToken) where TProperty : class;
	void LoadReference<TProperty>(T entity, Expression<Func<T, TProperty>> referenceProperty) where TProperty : class;
	ValueTask LoadReferenceAsync<TProperty>(T entity, Expression<Func<T, TProperty>> referenceProperty, CancellationToken cancellationToken) where TProperty : class;
}
