using Microsoft.EntityFrameworkCore;
using MVC_Demo_S04.Contexts;
using MVC_Demo_S04.Mapping;
using MVC_Demo_S04.Repositories.Classes;
using MVC_Demo_S04.Repositories.Interfaces;
using MVC_Demo_S04.Services.Classes;
using MVC_Demo_S04.Services.Interfaces;

namespace MVC_Demo_S04
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' was not found.");

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // register services in DI Container
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(connectionString,
                    sqlOptions => sqlOptions.EnableRetryOnFailure());
            });

            builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();

            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

            var app = builder.Build();

            // Create the configured database and apply pending migrations at startup.
            // This is safe for an empty local development database and prevents the
            // first request from failing simply because migrations were not applied
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                await dbContext.Database.MigrateAsync();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();

            /*
            - Singelton service can not depend on scoped service [Liftetime]
            - Scoped service can depend on singelton service
            
            - Singeltion -> Singelton
            - Singelton -> Not allowed -> Scoped
            - Scoped -> Scoped
            - Scoped -> allowed -> Singelton
            */
        }
    }
}