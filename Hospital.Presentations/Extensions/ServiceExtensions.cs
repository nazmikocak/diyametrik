using Hospital.Repositories.Contracts;
using Hospital.Repositories.Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Hospital.Presentations.Extensions
{
    public static class ServiceExtensions
    {
        public static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IDbConnection>(provider =>
                new SqlConnection(configuration.GetConnectionString("DefaultConnection")));
        }

        public static void ConfigureRepositoryManager(this IServiceCollection services)
        {
            services.AddScoped<IRepositoryManager, RepositoryManager>();
        }
    }
}
