using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TravelBooker.Api.Authorization.Policies.Attributes;
using TravelBooker.Api.Authorization.Policies.Requirements;
using TravelBooker.Api.Common.Models;
using TravelBooker.Application.App.Contracts.Services;
using TravelBooker.Application.User.Constants;
using TravelBooker.Application.User.Contracts.Services;

namespace TravelBooker.Api.Authorization.Policies.Handlers
{
    public class PermissionAuthorizationHandler(
    IUserAccountRolePermissionSectionCacheService userAccountRolePermissionService,
    IAppSectionCacheService appSectionCacheService,
    IUserAccountPermissionCacheService permissionCacheService) : AuthorizationHandler<PermissionAuthorizationRequirement>
    {
        private readonly IUserAccountRolePermissionSectionCacheService UserAccountRolePermissionService = userAccountRolePermissionService;

        private readonly IAppSectionCacheService _appSectionCacheService = appSectionCacheService;

        private readonly IUserAccountPermissionCacheService _permissonCacheService = permissionCacheService;

        private const string INVALID_PAYLOAD = $"Invalid arguments provided to {nameof(PermissionAuthorizationAttribute)}";

        private static string GenerateInvalidAppSectionAbrvMessage(string appSectionAbrv) =>
            $"Invalid app section abrv provided to {nameof(PermissionAuthorizationAttribute)}. The app section with abrv: {appSectionAbrv} could not be found!";

        private static string GenerateInvalidPermissionAbrvMessage(string permissionAbrv) =>
            $"Invalid permission abrvs provided to {nameof(PermissionAuthorizationAttribute)}. The permission with abrvs: {permissionAbrv} could not be found!";

        private List<long>? TryGetSectionPermissionsForUserRoleId(long userRoleId, long requestedAppSectionId, Dictionary<long, Dictionary<long, List<long>>> userAccountPermissionSectionIdsByRoleId)
        {
            List<long>? userRoleAppSectionPermissionIds = null;
            if (userAccountPermissionSectionIdsByRoleId.TryGetValue(userRoleId, out var sectionPermissionIdsForRole))
            {
                if (sectionPermissionIdsForRole.TryGetValue(requestedAppSectionId, out var permissionionIdsForRoleSection))
                {
                    if (!permissionionIdsForRoleSection.Any())
                    {
                        return null;
                    }
                    userRoleAppSectionPermissionIds = permissionionIdsForRoleSection;
                }
            }

            return userRoleAppSectionPermissionIds;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionAuthorizationRequirement requirement)
        {
            var user = context.User;
            if (user.Identity is null || !user.Identity.IsAuthenticated)
            {
                context.Fail();
                return;
            }
            var roleIds = user.FindFirstValue(JwtClaimTypes.AccountRoleIds);
            if (roleIds is null)
            {
                return;
            }
            var roleIdsCollection = roleIds!.Split(",").Select(x => long.Parse(x));

            var userAccountPermissionSectionIdsByRoleId = await UserAccountRolePermissionService.GetPermissionIdsByRoleAndSectionIdsAsync();
            var requestedAppSectionAbrv = requirement.AppSection;
            var requestedPermissionAbrvs = requirement.Permissions;
            var permissionOperator = requirement.PermissionOperator;

            var requestedPermissionAbrvsValid = requestedPermissionAbrvs.Any() && !requestedPermissionAbrvs.Any(x => String.IsNullOrWhiteSpace(x));

            if (String.IsNullOrWhiteSpace(requestedAppSectionAbrv) || !requestedPermissionAbrvsValid)
            {
                throw new ArgumentException(INVALID_PAYLOAD);
            }

            var requestedAppSection = await _appSectionCacheService.GetByAbrvAsync(requestedAppSectionAbrv);

            if (requestedAppSection is null)
            {
                var errorMessage = GenerateInvalidAppSectionAbrvMessage(requestedAppSectionAbrv);
                throw new ArgumentException(errorMessage);
            }

            var requestedPermissionIds = (await _permissonCacheService.GetAllItemsAsync())!.Where(x => requestedPermissionAbrvs.Contains(x.Abrv)).Select(x => x.Id).ToList();

            if (requestedPermissionIds.Count() != requestedPermissionAbrvs.Distinct().Count())
            {
                var errorMessage = GenerateInvalidPermissionAbrvMessage(String.Join(',', requestedPermissionAbrvs));
                throw new ArgumentException(errorMessage);
            }

            foreach (var userRoleId in roleIdsCollection)
            {
                var userRoleAppSectionPermissionIds = TryGetSectionPermissionsForUserRoleId(userRoleId, requestedAppSection.Id, userAccountPermissionSectionIdsByRoleId);
                if (userRoleAppSectionPermissionIds is null)
                {
                    continue;
                }
                var userHasRequestedPermissions = permissionOperator == PermissionOperator.And ?
                requestedPermissionIds.All(x => userRoleAppSectionPermissionIds.Any(y => y == x)) :
                requestedPermissionIds.Any(x => userRoleAppSectionPermissionIds.Any(y => y == x));

                if (userHasRequestedPermissions)
                {
                    context.Succeed(requirement);
                    return;
                }
                else
                {
                    context.Fail();
                    return;
                }

            }
        }
    }
}
