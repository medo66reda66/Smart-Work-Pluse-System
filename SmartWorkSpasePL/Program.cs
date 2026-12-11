
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

using SmartWorkSpaseADL.Data.Context;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Entities.DAL.Entities;
using SmartWorkSpaseADL.Repositories.Classes;
using SmartWorkSpaseADL.Repositories.Interfaces;

using SmartWorkSpasePLL.Services.Classes;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;

using SmartWorkSpasePL.BackgroundServices;

using System.Text;

namespace SmartWorkSpasePL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers
            builder.Services.AddControllers();

            // OpenAPI and Scalar
            builder.Services.AddOpenApi();

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            // Identity
            builder.Services.AddIdentity<Applicationuser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // Generic Repositories
            builder.Services.AddScoped<IRepository<CompanySetting>, Repository<CompanySetting>>();
            builder.Services.AddScoped<IRepository<Notification>, Repository<Notification>>();
            builder.Services.AddScoped<IRepository<OvertimeSession>, Repository<OvertimeSession>>();
            builder.Services.AddScoped<IRepository<Project>, Repository<Project>>();
            builder.Services.AddScoped<IRepository<ProjectTask>, Repository<ProjectTask>>();
            builder.Services.AddScoped<IRepository<Card>, Repository<Card>>();
            builder.Services.AddScoped<IRepository<AttendanceRecord>, Repository<AttendanceRecord>>();
            builder.Services.AddScoped<IRepository<Fine>, Repository<Fine>>();

            // Company Settings Service
            builder.Services.AddScoped<ICompanySettingService, CompanySettingService>();

            // Authentication Services
            builder.Services.AddScoped<IApplicationuserAuthServise, ApplicationuserAuthServise>();
            builder.Services.AddScoped<ITokenService, TokenService>();

            // Finance Service
            builder.Services.AddScoped<IFinanceService, FinanceService>();

            // HR Service
            builder.Services.AddScoped<IHrService, HrService>();

            // Admin Service
            builder.Services.AddScoped<IAdminService, AdminService>();

            // Overtime Service
            builder.Services.AddScoped<IOvertimeSessionService, OvertimeSessionService>();

            // Overtime Auto Stop Background Service
            builder.Services.AddHostedService<OvertimeAutoStopBackgroundService>();

            // Project Management Service
            builder.Services.AddScoped<IProjectService, ProjectService>();

            // Project Task Management Service
            builder.Services.AddScoped<IProjectTaskService, ProjectTaskService>();

            // Database Initializer
            builder.Services.AddScoped<IDBIntializer, DBIntializer>();

            // Profile Service
            builder.Services.AddScoped<IProfileService, ProfileService>();

            // Attendance Services
            builder.Services.AddScoped<IAttendanceRecordAndCardService, AttendanceRecordAndCardService>();
            builder.Services.AddScoped<ICardService, CardService>();
            builder.Services.AddScoped<IAttendanceRecordRepository, AttendanceRecordRepository>();

            // Fine Service
            builder.Services.AddScoped<IfineService, FineService>();
            builder.Services.AddScoped<IMnagerServise, MnagerServise>();

            // Rewards Service
            builder.Services.AddScoped<IRewardService, RewardService>();

            // Payroll Service
            builder.Services.AddScoped<IPayrollService, PayrollService>();

            // JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultForbidScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = "https://localhost:7295",
                    ValidAudience = "https://localhost:7295",

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            "Nf7$Pq19!sD@84LmZ#xT2wQvR%k9Hp36"
                        )
                    )
                };
            });

            // Hangfire - Daily Check-in Only
            builder.Services.AddHangfire(config =>
                config
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(
                        builder.Configuration.GetConnectionString("DefaultConnection")
                    )
            );

            builder.Services.AddHangfireServer();

            var app = builder.Build();

            // Database Initialization
            using (var scope = app.Services.CreateScope())
            {
                var service = scope.ServiceProvider
                    .GetRequiredService<IDBIntializer>();

                await service.Intialize();
            }

            // HTTP Request Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            // Hangfire Dashboard
            app.UseHangfireDashboard();

            // Daily Check-in Job
            RecurringJob.AddOrUpdate<IAttendanceRecordAndCardService>(
                "Daily-Checkin",
                service => service.RunDailyCheckin(),
                "30 16 * * 0-4",
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById(
                        "Egypt Standard Time"
                    )
                }
            );

            app.MapControllers();

            app.Run();
        }
    }
}
