using MongoDB.Driver;

namespace SmartMenu.Shared.Persistence;

public class TenantFilteredCollection<T> where T : ITenantEntity
{
    private readonly IMongoCollection<T> _inner;
    private readonly string _venueId;

    public TenantFilteredCollection(IMongoCollection<T> inner, string venueId)
    {
        _inner = inner;
        _venueId = venueId;
    }

    public IMongoCollection<T> Unfiltered => _inner;

    private FilterDefinition<T> TenantFilter =>
        Builders<T>.Filter.Eq(x => x.VenueId, _venueId);

    private FilterDefinition<T> CombineWithTenant(FilterDefinition<T> filter) =>
        Builders<T>.Filter.And(TenantFilter, filter);

    public async Task<List<T>> FindAsync(FilterDefinition<T> filter, CancellationToken ct = default) =>
        await _inner.Find(CombineWithTenant(filter)).ToListAsync(ct);

    public async Task<List<T>> FindAsync(System.Linq.Expressions.Expression<Func<T, bool>> filter, CancellationToken ct = default) =>
        await _inner.Find(CombineWithTenant(new ExpressionFilterDefinition<T>(filter))).ToListAsync(ct);

    public async Task<T?> FindOneAsync(FilterDefinition<T> filter, CancellationToken ct = default) =>
        await _inner.Find(CombineWithTenant(filter)).FirstOrDefaultAsync(ct);

    public async Task<T?> FindOneAsync(System.Linq.Expressions.Expression<Func<T, bool>> filter, CancellationToken ct = default) =>
        await _inner.Find(CombineWithTenant(new ExpressionFilterDefinition<T>(filter))).FirstOrDefaultAsync(ct);

    public async Task InsertOneAsync(T document, CancellationToken ct = default)
    {
        document.VenueId = _venueId;
        await _inner.InsertOneAsync(document, cancellationToken: ct);
    }

    public async Task<UpdateResult> UpdateOneAsync(
        FilterDefinition<T> filter,
        UpdateDefinition<T> update,
        CancellationToken ct = default) =>
        await _inner.UpdateOneAsync(CombineWithTenant(filter), update, cancellationToken: ct);

    public async Task<UpdateResult> UpdateOneAsync(
        System.Linq.Expressions.Expression<Func<T, bool>> filter,
        UpdateDefinition<T> update,
        CancellationToken ct = default) =>
        await _inner.UpdateOneAsync(CombineWithTenant(new ExpressionFilterDefinition<T>(filter)), update, cancellationToken: ct);

    public async Task<DeleteResult> DeleteOneAsync(FilterDefinition<T> filter, CancellationToken ct = default) =>
        await _inner.DeleteOneAsync(CombineWithTenant(filter), ct);

    public async Task InsertManyAsync(IEnumerable<T> documents, CancellationToken ct = default)
    {
        var docs = documents.ToList();
        foreach (var doc in docs)
            doc.VenueId = _venueId;
        await _inner.InsertManyAsync(docs, cancellationToken: ct);
    }
}
