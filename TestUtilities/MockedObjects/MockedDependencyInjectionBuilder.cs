using BusinessLayer.Services;
using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace TestUtilities.MockedObjects
{
    public class MockedDependencyInjectionBuilder
    {
        private IServiceCollection _serviceCollection = new ServiceCollection();

        public MockedDependencyInjectionBuilder() 
        {
        }

        public MockedDependencyInjectionBuilder AddMockdDBContext()
        {
            _serviceCollection = _serviceCollection
                .AddDbContext<SeminarDbContext>(options => options
                    .UseInMemoryDatabase(MockedDBContext.RandomDBName));

            return this;
        }

        public MockedDependencyInjectionBuilder AddScoped<T>(T objectToRegister)
            where T : class
        {
            _serviceCollection = _serviceCollection
                .AddScoped<T>(_ => objectToRegister);

            return this;
        }

        public MockedDependencyInjectionBuilder AddServices()
        {
            _serviceCollection = _serviceCollection
                .AddScoped<IManufacturerService, ManufacturerService>();

            return this;
        }

        public ServiceProvider Create()
        {
           return _serviceCollection.BuildServiceProvider();
        }
    }
}
