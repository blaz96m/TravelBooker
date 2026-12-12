using TravelBooker.Application.App.Contracts.Repositories;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.App;
using TravelBooker.Infrastructure.Common.Repositories;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.App.Repositories
{
    public class AppSectionRepository(AppDbContext context, IBaseEntityMapper<AppSection, AppSectionEntity> mapper)
    : BaseLookupRepository<AppSection, AppSectionEntity>(context, mapper), IAppSectionRepository;
}
