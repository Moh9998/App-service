using Microsoft.Extensions.DependencyInjection;

namespace App_service.Application;

public static class Dependcies
{
   public static IServiceCollection AddApplication(this IServiceCollection services)
   {
       // Add application services here
       return services;
    }

}
