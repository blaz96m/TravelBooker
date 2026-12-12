namespace TravelBooker.Domain.Common
{
    public class BaseDomainLookupModel : BaseDomainModel
    {
        public required string Abrv { get; set; }

        public required string Name { get; set; }
    }
}
