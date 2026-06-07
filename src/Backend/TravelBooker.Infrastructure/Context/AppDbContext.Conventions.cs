using Microsoft.EntityFrameworkCore;
using TravelBooker.Infrastructure.Common.Converters;

namespace TravelBooker.Infrastructure.Context;

public partial class AppDbContext
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>()
            .HaveConversion<UtcDateTimeConverter>();
    }
}
