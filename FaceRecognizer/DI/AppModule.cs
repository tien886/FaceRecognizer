
using FaceRecognizer.ViewModels;
using FaceRecognizer.Views;

namespace FaceRecognizer.DI;

public static class AppModule
{
    public static IServiceCollection RegisterDependency(this IServiceCollection services)
    {
        services.AddTransient<ChupKhuonMatView>();
        services.AddTransient<ManHinhChoView>();
        services.AddTransient<ChupKhuonMatViewModel>();
        services.AddTransient<ManHinhChoViewModel>();
        services.AddTransient<DiemDanhView>();
        services.AddTransient<DiemDanhViewModel>();
        return services;
    }
}
