using Microsoft.Extensions.Caching.Distributed;
using TravelBooker.Application.App.Contracts.Repositories;
using TravelBooker.Application.App.Contracts.Services;
using TravelBooker.Application.Common.Constants;
using TravelBooker.Application.Common.Services;
using TravelBooker.Domain.App;

namespace TravelBooker.Application.App.Services
{
    public class AppSectionCacheService(IDistributedCache cacheService, IAppSectionRepository repository)
    : BaseLookupCacheService<AppSection>(cacheService, CacheSectionKeys.AppSections, repository), IAppSectionCacheService
    {
    }
}
