using TravelBooker.Application.Common.Contracts.Mapping;
using TravelBooker.Application.Common.Contracts.Request;
using TravelBooker.Application.User.Contracts.Repositories;
using TravelBooker.Application.User.Filters;
using TravelBooker.Domain.User;
using TravelBooker.Infrastructure.Common.Repositories;
using TravelBooker.Infrastructure.Context;
using TravelBooker.Infrastructure.Entities;

namespace TravelBooker.Infrastructure.User.Repositories
{
    public class UserAccountTokenRepository(
        AppDbContext context,
        IBaseEntityMapper<UserAccountToken, UserAccountTokenEntity> mapper
        ) : BaseRepository<UserAccountTokenEntity, UserAccountToken, UserAccountTokenFilter>(context, mapper),
        IUserAccountTokenRepository
    {

        private const string UserLoginEmbedPath = $"{nameof(UserAccountTokenEntity.UserAccountLogin)}";
        protected override string[] AllowedEmbeds => [UserLoginEmbedPath];

        public async Task<IEnumerable<UserAccountToken>> FindTokenEntryAsync(IRequestModel<UserAccountTokenFilter> requestOptions)
        {
            var query = BuildQuery(requestOptions);
            return await GetResultsAsync(query);
        }

        protected override IQueryable<UserAccountTokenEntity> ApplyFilter(UserAccountTokenFilter filter, IQueryable<UserAccountTokenEntity> query)
        {
            query = base.ApplyFilter(filter, query);
            if (filter.UserAccountLoginId != null)
            {
                query = query.Where(x => x.UserAccountLoginId == filter.UserAccountLoginId);
            }

            if (filter.TokenType != null)
            {
                query = query.Where(x => x.TokenType == (int)filter.TokenType);
            }

            return query;
        }
    }
}
