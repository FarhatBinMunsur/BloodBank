using BloodBank.DAL.EF;
using BloodBank.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace BloodBank.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sql => sql.MigrationsAssembly("BloodBank.DAL")));
        
        services.AddScoped<IUserRepository, UserRepository>();
        
        services.AddScoped<IBloodRequestRepository, BloodRequestRepository>();
        
        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddScoped<IProfileRepository, ProfileRepository>();
        return services;
    }
}
