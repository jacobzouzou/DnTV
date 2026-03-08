using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
#if IOS
using WebKit;
#endif

namespace DnTVMauiApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();
#if ANDROID
        WebViewHandler.Mapper.AppendToMapping("AudioFix", (handler, view) =>
        {
            if (handler.PlatformView is Android.Webkit.WebView wv)
            {
                wv.Settings.JavaScriptEnabled = true;
                wv.Settings.MediaPlaybackRequiresUserGesture = false;
            }
        });
#endif
#if IOS
    WebViewHandler.Mapper.AppendToMapping("iOSAudioFix", (handler, view) =>
    {
        if (handler.PlatformView is WKWebView wk)
        {
            // Autorise lecture inline (utile pour certains players)
            wk.Configuration.AllowsInlineMediaPlayback = true;

            // Désactive l'obligation d'un geste utilisateur pour démarrer le média
            // (selon le comportement iOS, cela peut être nécessaire pour l'audio)
            wk.Configuration.MediaTypesRequiringUserActionForPlayback = WKAudiovisualMediaTypes.None;

            // Bonne pratique: si votre contenu tente un autoplay
            // wk.Configuration.AllowsAirPlayForMediaPlayback = true; // optionnel
        }
    });
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
