using Riok.Mapperly.Abstractions;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Domain.App;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.App.Mapping
{
    [Mapper]
    public partial class AppSectionEntityMapper : IBaseEntityMapper<AppSection, AppSectionEntity>
    {
        public partial AppSection ToDomain(AppSectionEntity entity);

        public partial AppSectionEntity ToEntity(AppSection domainModel);

    }
}
