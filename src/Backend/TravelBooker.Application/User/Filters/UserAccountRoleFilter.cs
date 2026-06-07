using TravelBooker.Application.Common.Models.Request;

namespace TravelBooker.Application.User.Filters
{
    public class UserAccountRoleFilter : BaseFilter
    {
        public string Name { get; set; } = string.Empty;
    }
}
