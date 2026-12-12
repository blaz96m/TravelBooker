using Microsoft.EntityFrameworkCore;
using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.Common.Extensions;
using TravelBooker.Application.User.Constants;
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
        protected override string[] AllowedEmbeds =>
        [
            UserAccountLoginEmbedKeys.LoginRolesWithRole,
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

        public async Task<int> VerifyUserAsync(long userAccountLoginId, CancellationToken cancellationToken) =>
            await ExecuteUpdateByIdAsync((x => x.IsVerified), userAccountLoginId, true);

        public async Task<IEnumerable<UserAccountLogin>> FindUserAccountLoginDataAsync(IRequestModel<UserAccountLoginFilter> requestModel, CancellationToken cancellationToken = default)
        {
            var query = BuildQuery(requestModel);
            return await GetResultsAsync(query, cancellationToken);
        }

        public async Task<UserAccountLogin> CreateUserAccountLoginAsync(UserAccountLogin domainModel, long userAccountRoleId, CancellationToken cancellationToken = default)
        {
            var entityModel = _entityMapper.ToEntity(domainModel);
            entityModel.UserAccountLoginRoles = [
                new UserAccountLoginRoleEntity {
                DateCreated = DateTime.UtcNow,
                UserAccountRoleId = userAccountRoleId,
                }
            ];
            return await CreateAndSaveAsync(entityModel, cancellationToken);

        }
    }
}
