namespace TravelBooker.Application.Common.Contracts.Mapping
{
    public interface IBaseEntityMapper<TDomain, TEntity>
    {
        TDomain ToDomain(TEntity entity);
        TEntity ToEntity(TDomain domainModel);

        // EF Core never populates reference/collection navigations to pre-existing related rows
        // after SaveChanges - only newly-set FKs are guaranteed. Used right after an insert.
        // Override only when TEntity has such navigations; default falls back to the full mapper.
        TDomain ToDomainAfterInsert(TEntity entity) => ToDomain(entity);
    }
}
