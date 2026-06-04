using TravelBooker.Application.Common.Models.Request;

namespace TravelBooker.Application.Common.Contracts.Request
{
    public interface IRequestModel
    {
        string[] Embeds { get; set; }
        bool Tracking { get; set; }
        SortOptions? SortOptions { get; set; }
    }

    public interface IRequestModel<TFilter> : IRequestModel
        where TFilter : class
    {
        TFilter Filter { get; set; }
    }

}
