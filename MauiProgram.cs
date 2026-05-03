using GloveBox.Data;
using GloveBox.Services;
using GloveBox.Services.Interfaces;
using GloveBox.ViewModels;
using GloveBox.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GloveBox
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "autosync.db");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
#if ANDROID
            builder.Services.AddSingleton<ICameraService, GloveBox.Platforms.Android.AndroidCameraService>();
#else
            builder.Services.AddSingleton<ICameraService, CameraService>();
#endif
            builder.Services.AddSingleton<ISettingsService, SettingsService>();

            builder.Services.AddTransient<VehicleListViewModel>();
            builder.Services.AddTransient<AddVehicleViewModel>();
            builder.Services.AddTransient<EditVehicleViewModel>();
            builder.Services.AddTransient<VehicleDetailViewModel>();
            builder.Services.AddTransient<AddFuelRecordViewModel>();
            builder.Services.AddTransient<EditFuelRecordViewModel>();
            builder.Services.AddTransient<AddRepairRecordViewModel>();
            builder.Services.AddTransient<EditRepairRecordViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            builder.Services.AddTransient<VehicleListPage>();
            builder.Services.AddTransient<AddVehiclePage>();
            builder.Services.AddTransient<EditVehiclePage>();
            builder.Services.AddTransient<VehicleDetailPage>();
            builder.Services.AddTransient<AddFuelRecordPage>();
            builder.Services.AddTransient<EditFuelRecordPage>();
            builder.Services.AddTransient<AddRepairRecordPage>();
            builder.Services.AddTransient<EditRepairRecordPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<PhotoViewerPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<IDatabaseService>();
                db.InitializeAsync().GetAwaiter().GetResult();
            }

            return app;
        }
    }
}
