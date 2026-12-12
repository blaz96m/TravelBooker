using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;
using TravelBooker.Application.User.Constants;

namespace TravelBooker.Application.User.Context
{
    public class CurrentUserContext(IHttpContextAccessor contextAccessor)
    {
        private readonly IHttpContextAccessor _contextAccessor = contextAccessor;

        private readonly string _unknownDevice = "Unknown";

        public IPAddress? UserIp
        {
            get
            {
                var httpContext = _contextAccessor.HttpContext;
                if (httpContext is not null)
                {
                    return httpContext.Connection.RemoteIpAddress;
                }
                return null;
            }
        }

        public string UserDevice
        {
            get
            {
                var httpContext = _contextAccessor.HttpContext;
                if (httpContext is not null)
                {
                    var deviceInfo = httpContext.Request.Headers.UserAgent.ToString();
                    return !String.IsNullOrWhiteSpace(deviceInfo) ? deviceInfo : _unknownDevice;
                }

                return _unknownDevice;
            }
        }

        public long? UserAccountLoginId
        {
            get
            {
                var httpContext = _contextAccessor.HttpContext;
                if (httpContext is not null && httpContext.User.Identity is not null)
                {
                    if (!httpContext.User.Identity.IsAuthenticated)
                    {
                        return null;
                    }
                    var accountLoginId = httpContext.User.FindFirstValue(JwtClaimTypes.AccountLoginId);
                    return accountLoginId != null ? long.Parse(accountLoginId) : null;
                }
                return null;
            }
        }
    }
}
