using Gym_ManagementSystem__1.DbContext;
using Gym_ManagementSystem__1.Entitys.Identity;
using Gym_ManagementSystem__1.MailHelpers;
using Gym_ManagementSystem__1.Profiles;
using Gym_ManagementSystem__1.Repositires.Classes;
using Gym_ManagementSystem__1.Repositires.interfaces;
using Gym_ManagementSystem__1.Services.Classes;
using Gym_ManagementSystem__1.Services.InterFaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Gym_ManagementSystem__1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            #region Services 
            builder.Services.AddDbContext<GymDbContext>(options => {

                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //options.UseSqlServer(builder.Configuration["ConnectionStrings: DefaultConnection"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IPlanReositiray, PlanRepositiray>();
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepositoey, MemberRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddAutoMapper( Config=>
            {
                Config.AddProfile(new MappingProfile());

            });
            builder.Services.AddScoped<ITrainerRepositry, TranierRepoSitory>();
            builder.Services.AddScoped<ITrainerService, TrainerServices>();
          //  builder.Services.AddScoped<IAnalyticservice, Analyticservice>();
          builder.Services.AddIdentity<ApplicationUser,IdentityRole>(options=>
          {
              options.User.RequireUniqueEmail = true;
              options.Password.RequireNonAlphanumeric = true;
              options.Lockout.MaxFailedAccessAttempts =5;
              options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
          }).AddEntityFrameworkStores<GymDbContext>()
            .AddDefaultTokenProviders();



            #endregion
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddScoped<IMailService, MailServier>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
        }
    }
}
