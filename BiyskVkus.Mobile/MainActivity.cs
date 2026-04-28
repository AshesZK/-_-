using Android.App;
using Android.Content.PM;
using Android.Graphics;
using Android.Net;
using Android.OS;
using Android.Views;
using Android.Webkit;
using Android.Widget;

namespace BiyskVkus.Mobile;

[Activity(
    Label = "@string/app_name",
    Name = "ru.biyskvkus22.mobile.MainActivity",
    Theme = "@style/AppTheme.Splash",
    MainLauncher = true,
    Exported = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize)]
public sealed class MainActivity : Activity
{
    private const string HomeUrl = "https://biysk-vkus22.ru/page41562498.html";

    private WebView? _webView;
    private LinearLayout? _offlinePanel;
    private ProgressBar? _progressBar;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        SetTheme(Resource.Style.AppTheme);
        base.OnCreate(savedInstanceState);

        Window?.SetStatusBarColor(Color.ParseColor("#1D1B16"));
        Window?.SetNavigationBarColor(Color.ParseColor("#1D1B16"));

        SetContentView(CreateLayout());
        ConfigureWebView();

        if (savedInstanceState is null)
        {
            LoadSite();
        }
    }

    public override void OnBackPressed()
    {
        if (_webView?.CanGoBack() == true)
        {
            _webView.GoBack();
            return;
        }

        base.OnBackPressed();
    }

    private View CreateLayout()
    {
        var root = new FrameLayout(this)
        {
            LayoutParameters = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.MatchParent)
        };

        _webView = new WebView(this)
        {
            LayoutParameters = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.MatchParent)
        };

        _progressBar = new ProgressBar(this, null, Android.Resource.Attribute.ProgressBarStyleHorizontal)
        {
            Indeterminate = false,
            Max = 100,
            Visibility = ViewStates.Gone,
            LayoutParameters = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ToPixels(3),
                GravityFlags.Top)
        };

        _offlinePanel = CreateOfflinePanel();

        root.AddView(_webView);
        root.AddView(_progressBar);
        root.AddView(_offlinePanel);

        return root;
    }

    private LinearLayout CreateOfflinePanel()
    {
        var panel = new LinearLayout(this)
        {
            Orientation = Orientation.Vertical,
            Gravity = GravityFlags.Center,
            Visibility = ViewStates.Gone
        };
        panel.SetBackgroundColor(Color.ParseColor("#FFF9EF"));
        panel.SetPadding(ToPixels(24), ToPixels(24), ToPixels(24), ToPixels(24));
        panel.LayoutParameters = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent);

        var title = new TextView(this)
        {
            Text = "Не удалось открыть сайт",
            TextSize = 22,
            Gravity = GravityFlags.Center,
            Typeface = Typeface.DefaultBold
        };
        title.SetTextColor(Color.ParseColor("#1D1B16"));

        var description = new TextView(this)
        {
            Text = "Проверьте интернет и нажмите кнопку ниже.",
            TextSize = 16,
            Gravity = GravityFlags.Center
        };
        description.SetTextColor(Color.ParseColor("#5B5348"));
        description.SetPadding(0, ToPixels(12), 0, ToPixels(20));

        var retry = new Button(this)
        {
            Text = "Повторить",
            AllCaps = false
        };
        retry.Click += (_, _) => LoadSite();

        panel.AddView(title, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));
        panel.AddView(description, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));
        panel.AddView(retry, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent)
        {
            Gravity = GravityFlags.Center
        });

        return panel;
    }

    private void ConfigureWebView()
    {
        if (_webView is null)
        {
            return;
        }

        var settings = _webView.Settings;
        settings.JavaScriptEnabled = true;
        settings.DomStorageEnabled = true;
        settings.LoadWithOverviewMode = true;
        settings.UseWideViewPort = true;
        settings.BuiltInZoomControls = false;
        settings.DisplayZoomControls = false;
        settings.MixedContentMode = MixedContentHandling.AlwaysAllow;

        _webView.SetWebViewClient(new AppWebViewClient(this));
        _webView.SetWebChromeClient(new AppWebChromeClient(this));
    }

    private void LoadSite()
    {
        _offlinePanel!.Visibility = ViewStates.Gone;
        _progressBar!.Visibility = ViewStates.Visible;
        _webView!.LoadUrl(HomeUrl);
    }

    private void ShowLoadError()
    {
        _progressBar!.Visibility = ViewStates.Gone;
        _offlinePanel!.Visibility = ViewStates.Visible;
    }

    private int ToPixels(int dp) => (int)(dp * Resources.DisplayMetrics.Density + 0.5f);

    private sealed class AppWebViewClient : WebViewClient
    {
        private readonly MainActivity _activity;

        public AppWebViewClient(MainActivity activity)
        {
            _activity = activity;
        }

        public override bool ShouldOverrideUrlLoading(WebView? view, IWebResourceRequest? request)
        {
            return ShouldOpenOutsideApp(request?.Url);
        }

        public override bool ShouldOverrideUrlLoading(WebView? view, string? url)
        {
            return !string.IsNullOrWhiteSpace(url) && ShouldOpenOutsideApp(Uri.Parse(url));
        }

        private bool ShouldOpenOutsideApp(Uri? uri)
        {
            if (uri is null || uri.Scheme is "http" or "https")
            {
                return false;
            }

            var intent = new Android.Content.Intent(Android.Content.Intent.ActionView, uri);
            _activity.StartActivity(intent);
            return true;
        }

        public override void OnPageFinished(WebView? view, string? url)
        {
            base.OnPageFinished(view, url);
            _activity._progressBar!.Visibility = ViewStates.Gone;
        }

        public override void OnReceivedError(WebView? view, IWebResourceRequest? request, WebResourceError? error)
        {
            base.OnReceivedError(view, request, error);

            if (request?.IsForMainFrame == true)
            {
                _activity.ShowLoadError();
            }
        }

        public override void OnReceivedHttpError(WebView? view, IWebResourceRequest? request, WebResourceResponse? errorResponse)
        {
            base.OnReceivedHttpError(view, request, errorResponse);

            if (request?.IsForMainFrame == true)
            {
                _activity.ShowLoadError();
            }
        }
    }

    private sealed class AppWebChromeClient : WebChromeClient
    {
        private readonly MainActivity _activity;

        public AppWebChromeClient(MainActivity activity)
        {
            _activity = activity;
        }

        public override void OnProgressChanged(WebView? view, int newProgress)
        {
            base.OnProgressChanged(view, newProgress);

            if (_activity._progressBar is null)
            {
                return;
            }

            _activity._progressBar.Progress = newProgress;
            _activity._progressBar.Visibility = newProgress >= 100
                ? ViewStates.Gone
                : ViewStates.Visible;
        }
    }
}
