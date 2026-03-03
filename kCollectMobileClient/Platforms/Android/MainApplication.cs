using Android.App;
using Android.Runtime;
using Microsoft.Extensions.Logging;

namespace kCollectMobileClient.Platforms.Android;

#if DEBUG
[Application(Debuggable = true)]
#else
[Application(Debuggable = false)]
#endif
public class MainApplication : MauiApplication
{
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    protected override MauiApp CreateMauiApp()
    {
        var app = MauiProgram.CreateMauiApp();
        var logger = app.Services.GetService<ILogger>();
        return app;
    }
}