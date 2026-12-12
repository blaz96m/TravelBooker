namespace TravelBooker.Infrastructure.Common.Models
{
    public abstract class BaseLookupEntity : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string Abrv { get; set; } = null!;
    }
}
