using Microsoft.AspNetCore.Authorization;
using TravelBooker.Api.Common.Models;

namespace TravelBooker.Api.Authorization.Policies.Attributes
{
    public class PermissionAuthorizationAttribute : AuthorizeAttribute
    {
        internal const string PolicyPrefix = "PermmisionAuthorization";

        private const string Seperator = "_";
        public PermissionAuthorizationAttribute(string appSection, PermissionOperator permissionOperator, string[] permissions)
        {
            Policy = $"{PolicyPrefix}{Seperator}{appSection}{Seperator}{(int)permissionOperator}{Seperator}{string.Join(",", permissions)}";
        }

        public PermissionAuthorizationAttribute(string appSection, string permission)
        {
            Policy = $"{PolicyPrefix}{Seperator}{appSection}{Seperator}{(int)PermissionOperator.And}{Seperator}{permission}";
        }

        public static (string, PermissionOperator, string[]) DeconstructPolicyArguments(string policyName)
        {
            var policyParts = policyName.Split("_");
            var appSection = policyParts[1];
            var permissionOperator = (PermissionOperator)int.Parse(policyParts[2]);
            var permissions = policyParts[3].Split(",");

            return (appSection, permissionOperator, permissions);
        }
    }
}
