using Android.App;
using Android.Content.PM;
using Avalonia.Android;
using MT5Clone.App;

namespace MT5Clone.Android;

[Activity(
    Label = "MT5 Clone",
    Theme = "@style/MyTheme.NoActionBar",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation |
                          ConfigChanges.ScreenSize |
                          ConfigChanges.UiMode |
                          ConfigChanges.ScreenLayout |
                          ConfigChanges.SmallestScreenSize)]
public class MainActivity : AvaloniaMainActivity<global::MT5Clone.App.App>
{
}
