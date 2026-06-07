using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using TravelBooker.Application.Common.Contracts.Persistence;
using TravelBooker.Infrastructure.Common.Factories;

namespace TravelBooker.Testing.User.Integration_Tests
{
    public class DataEncryptionServiceTest
    {
        private IDataEncryptionService _dataEncryptionService;
        public DataEncryptionServiceTest()
        {
            var provider = new ServiceCollection().
                AddDataProtection().
                Services.BuildServiceProvider().
                GetRequiredService<IDataProtectionProvider>();
            _dataEncryptionService = new DataEncryptionService(provider);
        }


    }
}
