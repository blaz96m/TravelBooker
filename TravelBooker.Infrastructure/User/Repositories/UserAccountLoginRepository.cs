using Microsoft.EntityFrameworkCore;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.Common.Extensions;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain;
using TravelBooker.Infrastructure.Common.Repositories;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;


namespace TravelBooker.Infrastructure.User.Repositories
{
    public sealed class UserAccountLoginRepository(AppDbContext context, IBaseEntityMapper<UserAccountLogin, UserAccountLoginEntity> mapper)
        : BaseRepository<UserAccountLoginEntity, UserAccountLogin, UserAccountLoginFilter>(context, mapper), IUserAccountLoginRepository
    {
        private const string TokensEmbedPath = nameof(UserAccountLoginEntity.UserAccountTokens);
        private const string LoginRolesEmbedPath = nameof(UserAccountLoginEntity.UserAccountLoginRoles);
        private const string LoginRolesWithRoleEmbedPath = $"{LoginRolesEmbedPath}.{nameof(UserAccountLoginRoleEntity.UserAccountRole)}";

        protected override string[] AllowedEmbeds { get; } =
        [
            TokensEmbedPath,
            LoginRolesEmbedPath,
            LoginRolesWithRoleEmbedPath,

        ];

        protected override IQueryable<UserAccountLoginEntity> ApplyFilter(UserAccountLoginFilter filter, IQueryable<UserAccountLoginEntity> query)
        {
            query = base.ApplyFilter(filter, query);
            if (!filter.Emails.IsEmpty())
            {
                query = query.Where(x => filter.Emails.Contains(x.Email));
            }

            return query;
        }
        public async Task<bool> UserAccountLoginDataExistsAsync(string email)
        {
            var dbSet = _context.Set<UserAccountLoginEntity>();
            return await dbSet.AnyAsync(x => x.Email == email);
        }

        public async Task<IEnumerable<UserAccountLogin>> FindUserAccountLoginDataAsync(IRequestModel<UserAccountLoginFilter> requestModel)
        {
            var query = BuildQuery(requestModel);
            return await GetResultsAsync(query);
        }

    }
}
