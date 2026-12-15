using Microsoft.Extensions.Logging;
using ShoppingList_MCh4E2.Services;
using ShoppingList_MCh4E2.ViewModels;
using ShoppingList_MCh4E2.Views;
using CommunityToolkit.Maui;

namespace ShoppingList_MCh4E2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<ShoppingListViewModel>();
            builder.Services.AddSingleton<CategoriesManagmentViewModel>();
            builder.Services.AddSingleton<ReadyShoppingListViewModel>();
            builder.Services.AddTransient<AddProductViewModel>();
            builder.Services.AddSingleton<FileService>();
            return builder.Build();
        }
    }
}
