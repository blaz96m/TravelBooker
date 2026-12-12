using Microsoft.AspNetCore.Authorization;
using TravelBooker.Api.Common.Models;

namespace TravelBooker.Api.Authorization.Policies.Requirements
{
    public class PermissionAuthorizationRequirement(string appSection, PermissionOperator permissionOperator, string[] permissions) : IAuthorizationRequirement
    {
        public string AppSection = appSection;

        public PermissionOperator PermissionOperator { get; set; } = permissionOperator;

        public string[] Permissions = permissions;
    }
}
