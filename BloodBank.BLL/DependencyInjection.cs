using BloodBank.BLL.Services;
using BloodBank.DAL;
using BloodBank.DAL.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace BloodBank.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration);
        
        services.AddScoped<IUserService, UserService>();
        
        services.AddScoped<IBloodRequestService, BloodRequestService>();
        
        services.AddScoped<INotificationService, NotificationService>();
       
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        
        services.AddScoped<IAdminService, AdminService>();
       
        services.AddScoped<IDonorService, DonorService>();
        
        services.AddScoped<IReceiverService, ReceiverService>();

        services.AddScoped<INotificationRepository, NotificationRepository>();

        services.AddScoped<IProfileService, ProfileService>();

        return services;
    }
}
