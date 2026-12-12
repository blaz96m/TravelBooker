using Microsoft.EntityFrameworkCore;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Domain.Common;
using TravelBooker.Infrastructure.Common.Extensions;
using TravelBooker.Infrastructure.Common.Models;
using TravelBooker.Infrastructure.Context;

namespace TravelBooker.Infrastructure.Common.Repositories
{
    public abstract class BaseLookupRepository<TLookupDomain, TLookupEntity>(AppDbContext context, IBaseEntityMapper<TLookupDomain, TLookupEntity> mapper)
    : IBaseLookupRepository<TLookupDomain>
    where TLookupEntity : BaseLookupEntity
    where TLookupDomain : BaseDomainLookupModel
    {
        private readonly AppDbContext _context = context;

        private readonly IBaseEntityMapper<TLookupDomain, TLookupEntity> _mapper = mapper;
        public async Task<IEnumerable<TLookupDomain>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var collection = await _context.Set<TLookupEntity>().AsNoTracking().ToListAsync(cancellationToken);
            return _mapper.ToDomain(collection).ToList();
        }
        public async Task<IEnumerable<TLookupDomain>> GetByIdsAsync(long[] ids, CancellationToken cancellationToken = default)
        {
            var collection = await _context.Set<TLookupEntity>().AsNoTracking().Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
            return _mapper.ToDomain(collection).ToList();
        }

        public async Task<IEnumerable<TLookupDomain>> GetByAbrvsAsync(string[] abrvs, CancellationToken cancellationToken = default)
        {
            var collection = await _context.Set<TLookupEntity>().AsNoTracking().Where(x => abrvs.Contains(x.Abrv)).ToListAsync(cancellationToken);
            return _mapper.ToDomain(collection).ToList();
        }
    }
}
