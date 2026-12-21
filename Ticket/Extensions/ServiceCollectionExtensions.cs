
using Data;
using Microsoft.EntityFrameworkCore;


namespace Ticket.Api.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// شسیشسی
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("TicketConnection");

        services.AddDbContext<EventDbContext>(options =>
         options.UseSqlServer(connectionString,
             sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "event")));

        services.AddDbContext<ReservationDbContext>(options =>
            options.UseSqlServer(connectionString,
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "reservation")));

        services.AddDbContext<PaymentDbContext>(options =>
            options.UseSqlServer(connectionString,
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "payment")));

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(connectionString,
                sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));

        return services;
    }
}
