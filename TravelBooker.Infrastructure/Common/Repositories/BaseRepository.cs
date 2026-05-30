using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Dynamic.Core;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Application.Common.Contracts.Request;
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
        where TFilter : IBaseFilter
    {
        protected readonly AppDbContext _context = context;
        protected readonly IBaseEntityMapper<TDomain, TEntity> _entityMapper = mapper;

        protected virtual IQueryable<TEntity> ApplyFilter(TFilter filter, IQueryable<TEntity> query)
        {
            return FilterHelper<TEntity>.ApplyBaseFilter(query, filter);

        }

        protected abstract IQueryable<TEntity> ApplyEmbeds(string[] embeds, IQueryable<TEntity> query);

        public virtual IQueryable<TEntity> ApplyPagination(IQueryable<TEntity> query, PaginationOptions paginationOptions)
            => query.Skip((paginationOptions.PageNumber - 1) * paginationOptions.PageSize).Take(paginationOptions.PageSize);

        protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, SortOptions sortModel)
        {
            var sortingQuery = SortingBuilder.CreateSortingQuery<TEntity>(sortModel);
            if (!String.IsNullOrWhiteSpace(sortingQuery))
            {
                query = query.OrderBy(sortingQuery);
            }
            return query;
        }

        protected virtual IQueryable<TEntity> BuildQuery(IRequestModel<TFilter> requestModel)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            query = ApplyFilter(requestModel.Filter, query);

            var embeds = requestModel.Embeds;
            if (!String.IsNullOrWhiteSpace(embeds))
            {
                var embedList = embeds.Split(",");
                query = ApplyEmbeds(embedList, query);
            }

            var sortOptions = requestModel.SortOptions;
            if (sortOptions is not null)
            {
                query = ApplySorting(query, sortOptions);
            }

            if (!requestModel.Tracking)
            {
                query = query.AsNoTracking();
            }

            return query;
        }

        protected virtual IQueryable<TEntity> BuildQuery(IRequestModel requestModel)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            var embeds = requestModel.Embeds;
            if (!String.IsNullOrWhiteSpace(embeds))
            {
                var embedList = embeds.Split(",");
                query = ApplyEmbeds(embedList, query);
            }
            var sortOptions = requestModel.SortOptions;
            if (sortOptions is not null)
            {
                query = ApplySorting(query, sortOptions);
            }
            if (!requestModel.Tracking)
            {
                query = query.AsNoTracking();
            }

            return query;
        }

        protected virtual IQueryable<TEntity> BuildQuery(long id, IRequestModel requestOptions)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();
            query = query.Where(x => x.Id == id);

            if (!String.IsNullOrWhiteSpace(requestOptions.Embeds))
            {
                var embedList = requestOptions.Embeds.Split(",");
                query = ApplyEmbeds(embedList, query);
            }

            if (!requestOptions.Tracking)
            {
                query = query.AsNoTracking();
            }

            return query;
        }

        protected virtual void InitializeEntity(TEntity entity)
        {
            entity.DateCreated = DateTime.UtcNow;
            entity.DateUpdated = DateTime.UtcNow;
        }

        protected async Task<List<TDomain>> GetResultsAsync(
        IQueryable<TEntity> query,
        PaginationOptions? paginationModel = null,
        CancellationToken cancellationToken = default)
        {
            if (paginationModel is not null)
            {
                query = ApplyPagination(query, paginationModel);
            }

            var entities = await query.ToListAsync(cancellationToken);

            return _entityMapper.ToDomain(entities).ToList();
        }

        protected async Task<TDomain?> GetResultAsync(
        IQueryable<TEntity> query,
        CancellationToken cancellationToken = default)
        {
            var entity = await query.SingleOrDefaultAsync(cancellationToken);
            return entity is null ? default : _entityMapper.ToDomain(entity);
        }
        protected async Task<PagedList<TDomain>> MaterializeToPagedListAsync(IQueryable<TEntity> query, PaginationOptions paginationModel, CancellationToken cancellationToken = default)
        {
            var count = await query.CountAsync(cancellationToken);
            var result = await GetResultsAsync(query, paginationModel, cancellationToken);
            return PagedList<TDomain>.ToPagedList(result, count, paginationModel.PageNumber, paginationModel.PageSize);
        }


        public async Task<TDomain> CreateAsync(TDomain domainModel)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            InitializeEntity(entityModel);
            await _context.AddAsync(entityModel);
            return _entityMapper.ToDomain(entityModel);
        }

        public bool Delete(TDomain domain)
        {
            var entityModel = _entityMapper.ToEntity(domain);
            _context.Remove(entityModel);
            return true;
        }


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

        public TDomain Update(TDomain domainModel)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            _context.Update(entityModel);
            return _entityMapper.ToDomain(entityModel);
        }


        public async Task SaveAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
            => await _context.Database.BeginTransactionAsync(cancellationToken);

        public async Task<TDomain> CreateAndSaveAsync(TDomain domainModel)
        {
            var createdEntity = await CreateAsync(domainModel);
            await _context.SaveChangesAsync();
            return createdEntity;
        }

        public async Task<TDomain> UpdateAndSaveAsync(TDomain domainModel)
        {
            var updatedEntity = Update(domainModel);
            await _context.SaveChangesAsync();
            return updatedEntity;
        }

        public async Task<bool> DeleteAndSaveAsync(TDomain domainModel)
        {
            Delete(domainModel);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

