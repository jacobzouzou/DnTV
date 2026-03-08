namespace DnTVMauiApp;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DntvWebView.Source = "https://tv.num221tech.com:5443/LiveApp/streams/dntv.m3u8";
    }
}
