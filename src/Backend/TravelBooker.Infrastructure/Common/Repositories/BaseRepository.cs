using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.Common.Extensions;
using TravelBooker.Application.Common.Models.Request;
using TravelBooker.Application.Common.Models.Response;
using TravelBooker.Infrastructure.Common.Extensions;
using TravelBooker.Infrastructure.Common.Models;
using TravelBooker.Infrastructure.Common.Utils;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Utils;

namespace TravelBooker.Infrastructure.Common.Repositories
{
    public abstract class BaseRepository<TEntity, TDomain, TFilter>(
        AppDbContext context,
        IBaseEntityMapper<TDomain, TEntity> mapper
        ) : IBaseRepository<TDomain>
        where TEntity : BaseEntity
        where TFilter : BaseFilter
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBaseEntityMapper<TDomain, TEntity> _entityMapper = mapper;

        protected virtual IQueryable<TEntity> ApplyEmbed(string embed, IQueryable<TEntity> query) => query.Include(embed);

        protected abstract string[] AllowedEmbeds { get; }

        protected virtual void InitializeEntity(TEntity entity)
        {
            entity.DateCreated = DateTime.UtcNow;
            entity.DateUpdated = DateTime.UtcNow;
        }

        protected virtual IQueryable<TEntity> ApplyFilter(TFilter filter, IQueryable<TEntity> query)
            => FilterHelper<TEntity>.ApplyBaseFilter(query, filter);

        protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, SortOptions sortModel)
        {
            var sortingQuery = SortingBuilder.CreateSortingQuery<TEntity>(sortModel);
            if (!string.IsNullOrWhiteSpace(sortingQuery))
            {
                query = query.OrderBy(sortingQuery);
            }
            return query;
        }

        public virtual IQueryable<TEntity> ApplyPagination(IQueryable<TEntity> query, PaginationOptions paginationOptions)
            => query.Skip((paginationOptions.PageNumber - 1) * paginationOptions.PageSize).Take(paginationOptions.PageSize);

        protected virtual IQueryable<TEntity> BuildQuery(IRequestModel<TFilter> requestOptions)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            query = ApplyFilter(requestOptions.Filter, query);

            if (!requestOptions.Embeds.IsEmpty())
                query = HandleEmbeds(requestOptions.Embeds, query);

            if (requestOptions.SortOptions is not null)
                query = ApplySorting(query, requestOptions.SortOptions);

            if (!requestOptions.Tracking)
                query = query.AsNoTracking();

            return query;
        }

        private string ResolveEmbedProp(string embedProperty)
        {
            {
                if (AllowedEmbeds.IsEmpty())
                {
                    return String.Empty;
                }
                var embedKey = AllowedEmbeds.FirstOrDefault(x => x.Equals(embedProperty, StringComparison.InvariantCultureIgnoreCase));
                if (String.IsNullOrWhiteSpace(embedKey))
                {
                    throw new ArgumentException($"The embed key: {embedProperty} is not valid for entity type: {typeof(TEntity).Name}");
                }

                return embedKey;
            }

        }

        private IQueryable<TEntity> HandleEmbeds(string[] embedList, IQueryable<TEntity> query)
        {
            foreach (var embedProperty in embedList)
            {
                var resolvedEmbedKey = ResolveEmbedProp(embedProperty);
                if (!String.IsNullOrWhiteSpace(resolvedEmbedKey))
                {
                    query = ApplyEmbed(resolvedEmbedKey, query);
                }
            }
            return query;
        }

        protected virtual IQueryable<TEntity> BuildQuery(IRequestModel requestOptions)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();

            if (!requestOptions.Embeds.IsEmpty())
                query = HandleEmbeds(requestOptions.Embeds, query);

            if (requestOptions.SortOptions is not null)
                query = ApplySorting(query, requestOptions.SortOptions);

            if (!requestOptions.Tracking)
                query = query.AsNoTracking();

            return query;
        }

        protected virtual IQueryable<TEntity> BuildQuery(long id, IRequestModel requestOptions)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>().Where(x => x.Id == id);

            if (!requestOptions.Embeds.IsEmpty())
                query = HandleEmbeds(requestOptions.Embeds, query);

            if (!requestOptions.Tracking)
                query = query.AsNoTracking();

            return query;
        }

        protected async Task<List<TDomain>> GetResultsAsync(
            IQueryable<TEntity> query,
            CancellationToken cancellationToken = default)
        {
            var entities = await query.ToListAsync(cancellationToken);
            return _entityMapper.ToDomain(entities).ToList();
        }

        protected async Task<List<TDomain>> GetResultsAsync(
            IQueryable<TEntity> query,
            PaginationOptions? paginationOptions,
            CancellationToken cancellationToken = default)
        {
            if (paginationOptions is not null)
                query = ApplyPagination(query, paginationOptions);

            return await GetResultsAsync(query, cancellationToken);
        }

        protected async Task<TDomain?> GetResultAsync(
            IQueryable<TEntity> query,
            CancellationToken cancellationToken = default)
        {
            var entity = await query.SingleOrDefaultAsync(cancellationToken);
            return entity is null ? default : _entityMapper.ToDomain(entity);
        }

        protected async Task<PagedList<TDomain>> MaterializeToPagedListAsync(
            IQueryable<TEntity> query,
            PaginationOptions paginationOptions,
            CancellationToken cancellationToken = default)
        {
            var count = await query.CountAsync(cancellationToken);
            var result = await GetResultsAsync(query, paginationOptions, cancellationToken);
            return PagedList<TDomain>.ToPagedList(result, count, paginationOptions.PageNumber, paginationOptions.PageSize);
        }

        protected async Task CreateAsync(TEntity entityModel, CancellationToken cancellationToken = default)
        {
            InitializeEntity(entityModel);
            await _context.AddAsync(entityModel, cancellationToken);
        }

        protected void Create(TEntity entityModel)
        {
            InitializeEntity(entityModel);
            _context.Add(entityModel);
        }


        public async Task<TDomain> CreateAndSaveAsync(TDomain domainModel, CancellationToken cancellationToken = default)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            await CreateAsync(entityModel, cancellationToken);
            await _context.SaveChangesAsync();
            return _entityMapper.ToDomainAfterInsert(entityModel);
        }

        protected async Task<int> ExecuteUpdateByIdAsync(Expression<Func<TEntity, bool>> propToUpdate, long entityId, bool valueToSet) =>
            await _context.Set<TEntity>().Where(x => x.Id == entityId).ExecuteUpdateAsync(setter => setter.SetProperty(propToUpdate, valueToSet
                ));

        protected async Task<TDomain> CreateAndSaveAsync(TEntity entityModel, CancellationToken cancellationToken = default, bool useAddAsync = false)
        {
            if (useAddAsync)
            {
                await CreateAsync(entityModel, cancellationToken);
            }
            else
            {
                Create(entityModel);
            }
            await _context.SaveChangesAsync();
            return _entityMapper.ToDomainAfterInsert(entityModel);
        }

        public bool Delete(TDomain domainModel)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            _context.Remove(entityModel);
            return true;
        }

        public async Task<bool> DeleteAndSaveAsync(TDomain domainModel)
        {
            Delete(domainModel);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task SaveAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
            => await _context.Database.BeginTransactionAsync(cancellationToken);

        public async Task<IEnumerable<TDomain>> GetAllAsync(IRequestModel requestModel, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(requestModel);
            return await GetResultsAsync(query, null, cancellationToken);
        }

        public async Task<TDomain?> GetSingleAsync(long id, IRequestModel requestOptions, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(id, requestOptions);
            return await GetResultAsync(query, cancellationToken);
        }

        public void Update(TDomain domainModel)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            _context.Update(entityModel);
        }

        public async Task<TDomain> UpdateAndSaveAsync(TDomain domainModel)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            _context.Update(entityModel);
            await _context.SaveChangesAsync();
            var result = _entityMapper.ToDomain(entityModel);
            return result;
        }

    }
}
