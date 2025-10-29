using GymMangementBLL;
using GymMangementBLL.Services.Classes;
using GymMangementBLL.Services.Interfaces;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Data.DataSeed;
using GymMangementDAL.Repositories.Classes;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GymMangementSystemPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            IServiceCollection services = builder.Services;

            services.AddControllersWithViews();

            services.AddDbContext<GymDbContext>(options =>
            {
                options.UseInMemoryDatabase("GymDbInMemory");
            });

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<ISessionRepository, SessionRepository>();
            services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
            services.AddAutoMapper(x => x.AddProfile(new MappingProfiles()));
            services.AddScoped(typeof(IAnalyticsServices), typeof(AnalyticsService));
            services.AddScoped<ITraincerService, TrainerService>();
            services.AddScoped<IPlanServices, PlanServices>();
            services.AddScoped<ISessionServices, SessionServices>();
            services.AddScoped<IMemberServices, MemberServices>();

            var app = builder.Build();

            #region ✅ Data Seeding (for InMemory)
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
                
                GymDbContextSeeding.SeedData(dbContext);
            }
            #endregion

            IHostEnvironment env = app.Environment;
            if (!env.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
