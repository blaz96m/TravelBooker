namespace TravelBooker.Domain.Common
{
    public class BaseDomainModel
    {
        public long Id { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
    }
}
