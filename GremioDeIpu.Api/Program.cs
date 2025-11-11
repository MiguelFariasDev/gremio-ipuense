using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Services;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Api;

public class Program
{

    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureServices(builder);
        
        ConfigureServiceInjections(builder);

        var app = builder.Build();

        ConfigureApp(app);
    }
    
    static void ConfigureServiceInjections(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IAccountsPayableService, AccountsPayableService>();
        builder.Services.AddScoped<IAssemblerService, AssemblerService>();
        builder.Services.AddScoped<ICancellationService, CancellationService>();
        builder.Services.AddScoped<IDashboardService, DashboardService>();
        builder.Services.AddScoped<IExpenseService, ExpenseService>();
        builder.Services.AddScoped<IFinancialReportService, FinancialReportService>();
        builder.Services.AddScoped<IMiscRevenueService, MiscRevenueService>();
        builder.Services.AddScoped<INavigationService, NavigationService>();
        builder.Services.AddScoped<IParkingService, ParkingService>();
        builder.Services.AddScoped<IParkingReportService, ParkingReportService>();
        builder.Services.AddScoped<ISystemSettingsService, SystemSettingService>();
        builder.Services.AddScoped<ITransferService, TransferService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IOverduePaymentsService, OverduePaymentsService>();
    }

    static void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        // CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", policy =>
            {
                policy
                    .WithOrigins(
                        "http://localhost:8080"
                    )
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql
            (
                builder.Configuration.GetConnectionString("DefaultConnection"))
        );
    }

    static void ConfigureApp(WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        
        //app.UseHttpsRedirection();

        app.UseCors("AllowFrontend");
        
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}

