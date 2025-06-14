using Hospital.Repositories.Contracts;
using Hospital.Repositories.Dapper;
using Hospital.Services.Abstract;
using Hospital.Services.Concrete;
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


        public static void ConfigureServiceManager(this IServiceCollection services) 
        {
            services.AddScoped<IServiceManager, ServiceManager>();
        }


        //public static void RegisterRepositories(this IServiceCollection services)
        //{
        //    services.AddScoped<IDiabetesRepository, DiabetesRepository>();
        //    services.AddScoped<IPatientRepository, PatientRepository>();
        //    services.AddScoped<IDoctorRepository, DoctorRepository>();
        //}


        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IDiabetesService, DiabetesService>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IDoctorService, DoctorService>();
        }
    }
}