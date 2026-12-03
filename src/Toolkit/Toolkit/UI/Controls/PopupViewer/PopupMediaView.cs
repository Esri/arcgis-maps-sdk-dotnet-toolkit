// /*******************************************************************************
//  * Copyright 2012-2018 Esri
//  *
//  *  Licensed under the Apache License, Version 2.0 (the "License");
//  *  you may not use this file except in compliance with the License.
//  *  You may obtain a copy of the License at
//  *
//  *  http://www.apache.org/licenses/LICENSE-2.0
//  *
//  *   Unless required by applicable law or agreed to in writing, software
//  *   distributed under the License is distributed on an "AS IS" BASIS,
//  *   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  *   See the License for the specific language governing permissions and
//  *   limitations under the License.
//  ******************************************************************************/

using Esri.ArcGISRuntime.Mapping.Popups;
using Esri.ArcGISRuntime.Toolkit.Internal;
using Timer = System.Timers.Timer;

#if WPF
using Esri.ArcGISRuntime.UI;
using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Xaml;
#elif MAUI
using DispatcherTimer = Microsoft.Maui.Dispatching.IDispatcherTimer;
#elif WINDOWS_XAML
using Esri.ArcGISRuntime.UI;
using Windows.Foundation;
#if WINUI
using Microsoft.UI.Xaml.Media.Imaging;
#elif WINDOWS_UWP
using Windows.UI.Xaml.Media.Imaging;
#endif
#endif

#if MAUI
namespace Esri.ArcGISRuntime.Toolkit.Maui.Primitives
#else
namespace Esri.ArcGISRuntime.Toolkit.Primitives
#endif
{
    public partial class PopupMediaView
    {
        private double _lastChartSize = 0;
        private const double MaxChartSize = 1024;
        private DispatcherTimer? _refreshTimer;
#if WPF || WINUI
        private readonly PopupImageLoader _imageLoader = new();

        /// <summary>
        /// Gets a value indicating whether the popup image failed to load.
        /// </summary>
        public bool HasImageError
        {
            get => (bool)GetValue(HasImageErrorProperty);
            private set => SetValue(HasImageErrorProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="HasImageError"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty HasImageErrorProperty =
            PropertyHelper.CreateProperty<bool, PopupMediaView>(
                nameof(HasImageError), false);
#endif

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupMediaView"/> class.
        /// </summary>
        public PopupMediaView()
        {
#if !MAUI
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VerticalContentAlignment = VerticalAlignment.Stretch;
#else
            HorizontalOptions = LayoutOptions.Fill;
            VerticalOptions = LayoutOptions.Fill;
#endif

#if WPF || WINUI
            _imageLoader.ImageErrorChanged += hasError => HasImageError = hasError;
#endif
#if WINUI
            _imageLoader.ImageLoaded += OnMediaLoaded;
#endif

            Loaded += OnViewLoaded;
            Unloaded += OnViewUnloaded;
        }

        private void UpdateMedia(Size desiredSize)
        {
            if (PopupMedia is null || PopupMedia.Value is null)
            {
                Content = null;
                return;
            }
            if (PopupMedia.Type == PopupMediaType.Image)
            {
                UpdateImage();
            }
            else
            {
                UpdateChart(desiredSize);
            }
        }

        private void UpdateImage()
        {
            if (PopupMedia is null)
            {
                Content = null;
            }
            else if (PopupMedia.Type == PopupMediaType.Image)
            {
                _lastChartSize = 0;
#if MAUI && __IOS__
                Image img = Content as Image ?? (Content as Maui.Internal.HyperlinkContentView)?.Content as Image ?? new Image();
#else
                Image img = Content as Image ?? new Image();
#endif
                var sourceUrl = PopupMedia.Value?.SourceUrl;
#if WPF || WINUI
                _imageLoader.UpdateSource(img, sourceUrl, _refreshTimer?.IsEnabled == true);
#if WPF
                System.Windows.Automation.AutomationProperties.SetName(img, GetAltText() ?? string.Empty);
#else
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetAutomationId(img, "FlipViewImage");
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(img, GetAltText() ?? string.Empty);
#endif
#else
                if (!string.IsNullOrEmpty(sourceUrl))
                {
#if MAUI
                    if (img.Source is not RuntimeStreamImageSource rsis || rsis.Source?.OriginalString != sourceUrl || _refreshTimer?.IsRunning == true)
                    {
                        if (TryCreateImageSource(sourceUrl, out var source, _refreshTimer?.IsRunning == true))
                        {
#else
                    if (img.Source is not BitmapImage bmi || bmi.UriSource?.OriginalString != sourceUrl || _refreshTimer?.IsEnabled == true)
                    {
                        if (TryCreateImageSource(sourceUrl, out var source, _refreshTimer?.IsEnabled == true))
                        {
#endif
                            img.Source = source;
                        }
                    }
                }
#endif

#if MAUI && __IOS__
                UpdateImageContent(img);
#else
                if (!string.IsNullOrEmpty(PopupMedia.Value?.LinkUrl) && Uri.TryCreate(PopupMedia.Value?.LinkUrl, UriKind.Absolute, out var linkUrl))
                {
#if MAUI
                    img.GestureRecognizers.Clear();
                    var tapGesture = new TapGestureRecognizer();
#if WINDOWS
                    tapGesture.Tapped += Image_Tapped;
#elif __ANDROID__
                    tapGesture.Tapped += (_, _) => OpenImageLink(PopupMedia);
#else
                    tapGesture.Tapped += (s, e) => _ = Launcher.LaunchUriAsync(linkUrl);
#endif
                    img.GestureRecognizers.Add(tapGesture);
#else
                    img.Tag = linkUrl;
#if WPF
                    if (img.Cursor != Cursors.Hand)
                    {
                        img.Cursor = Cursors.Hand;
                        img.MouseLeftButtonDown += (s, e) => _ = Launcher.LaunchUriAsync((s as Image)?.Tag as Uri);
                    }
                    img.Focusable = true;
                    img.PreviewKeyUp += (s, e) =>
                        {
                            if (e.Key == Key.Enter || e.Key == Key.Space)
                                Launcher.LaunchUriAsync((s as Image)?.Tag as Uri);
                        };
                    KeyboardNavigation.SetIsTabStop(img, true);
#elif WINDOWS_XAML
                    img.Tapped += (s, e) => _ = Launcher.LaunchUriAsync((s as Image)?.Tag as Uri);
                    //img.PreviewKeyUp += (s, e) =>
                    //{
                    //    if (e.Key == Windows.System.VirtualKey.Enter || e.Key == Windows.System.VirtualKey.Space)
                    //        Launcher.LaunchUriAsync((s as Image)?.Tag as Uri);
                    //};
                    img.IsTabStop = true;
#endif
#endif
                }
#if MAUI && __ANDROID__
                else
                {
                    img.GestureRecognizers.Clear();
                    if (img.Handler?.PlatformView is Android.Views.View platformView)
                        platformView.Focusable = false;
                }
#endif
#if MAUI && WINDOWS
                UpdateImageAccessibility(img);
#elif MAUI && __ANDROID__
                SemanticProperties.SetDescription(img, GetAltText());
#endif
                Content = img;
#endif
            }
        }

        private async void UpdateChart(Size desiredSize)
        {
            var oldContent = base.Content;
            if (PopupMedia is null || PopupMedia.Value is null)
            {
                Content = null;
                return;
            }
            if (PopupMedia.Type != PopupMediaType.Image) // Chart
            {
                var desiredWidth = desiredSize.Width;
                if (desiredWidth > MaxChartSize)
                    desiredWidth = MaxChartSize;
                else if (desiredWidth < 1)
                    desiredWidth = 0;
                if (desiredWidth == 0)
                {
                    _lastChartSize = 0;
                    Content = null;
                }
                else if (_lastChartSize != desiredWidth)
                {
                    _lastChartSize = desiredWidth;
                    try
                    {
#if MAUI
                        Content = await GenerateChartAsync(desiredWidth, desiredWidth, DeviceDisplay.Current.MainDisplayInfo.Density * 96);
#elif WPF
                        Content = await GenerateChartAsync(desiredWidth, desiredWidth, VisualTreeHelper.GetDpi(this).PixelsPerInchX);
#elif WINUI
                        Content = await GenerateChartAsync(desiredWidth, desiredWidth, (XamlRoot?.RasterizationScale ?? 1) * 96);
                        if (Content is Image)
                            OnMediaLoaded();
#elif WINDOWS_UWP
                        Content = await GenerateChartAsync(desiredWidth, desiredWidth, Windows.Graphics.Display.DisplayInformation.GetForCurrentView()?.LogicalDpi ?? 96);
#endif
                    }
                    catch
                    {
                        Content = null;
                    }
                }
            }
        }

        private async Task<Image?> GenerateChartAsync(double width, double height, double dpi)
        {
            if (PopupMedia is null || width < 1 || height < 1)
                return null;
            var scalefactor = dpi / 96;
            try
            {
                Mapping.ChartImageStyle style = Mapping.ChartImageStyle.Neutral;
#if MAUI
                switch (Application.Current?.RequestedTheme)
                {
                    case Microsoft.Maui.ApplicationModel.AppTheme.Dark: style = Mapping.ChartImageStyle.Dark; break;
                    case Microsoft.Maui.ApplicationModel.AppTheme.Light: style = Mapping.ChartImageStyle.Light; break;
                    default: style = Mapping.ChartImageStyle.Neutral; break;
                }
#elif WINDOWS_XAML
                switch (ActualTheme)
                {
                    case ElementTheme.Dark: style = Mapping.ChartImageStyle.Dark; break;
                    case ElementTheme.Light: style = Mapping.ChartImageStyle.Light; break;
                    default: style = Mapping.ChartImageStyle.Neutral; break;
                }
#endif
                var chart = await PopupMedia.GenerateChartAsync(new Mapping.ChartImageParameters((int)(width * scalefactor), (int)(height * scalefactor)) { Dpi = (float)dpi, Style = style });
                var source = await chart.Image.ToImageSourceAsync();
                var img = new Image() { Source = source };
#if WPF
                System.Windows.Automation.AutomationProperties.SetName(img, GetAltText());
#elif WINUI
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetAutomationId(img, "FlipViewChartImage");
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(img, GetAltText());
#endif
                return img;
            }
            catch { return null; }
        }

        /// <summary>
        /// Gets or sets the PopupMedia to be displayed.
        /// </summary>
        public PopupMedia? PopupMedia
        {
            get => (PopupMedia)GetValue(PopupMediaProperty);
            set => SetValue(PopupMediaProperty, value);
        }

        /// <summary>
        /// Identifies the <see cref="PopupMedia"/> dependency property.
        /// </summary>
        public static readonly DependencyProperty PopupMediaProperty =
            PropertyHelper.CreateProperty<PopupMedia, PopupMediaView>(nameof(PopupMedia), null, (s, oldValue, newValue) => s.OnPopupMediaPropertyChanged());

        private void OnPopupMediaPropertyChanged()
        {
            System.Diagnostics.Debug.WriteLine(
    $"View={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this)} " +
    $"Type={PopupMedia?.Type} " + 
    $"URL={PopupMedia?.Value?.SourceUrl}");
#if WPF || WINUI
            _imageLoader.Cancel(clearSource: PopupMedia?.Type != PopupMediaType.Image);
            HasImageError = false;
#endif
            // Stop any existing timer
            StopRefreshTimer();
            _lastChartSize = 0;
            if (PopupMedia?.Type == PopupMediaType.Image)
            {
                UpdateImage();
                if (IsLoaded)
                    StartRefreshTimer(PopupMedia.ImageRefreshInterval);
            }
            else
            {
#if MAUI && __IOS__
                Content = null;
#endif
                InvalidateMeasure(); // Forces recalculation of available space for generating a new chart
            }
            UpdateAltText();
#if MAUI && (WINDOWS || __ANDROID__)
            UpdateChartTabStop();
#endif
        }

        private void UpdateAltText()
        {
            string? altText = GetAltText();
#if WPF
            this.ToolTip = altText;
#elif WINUI
            ToolTipService.SetToolTip(this, altText);
            UpdateFlipViewItemAutomationName(altText);
#elif MAUI
            ToolTipProperties.SetText(this, altText);
#if WINDOWS
            SemanticProperties.SetDescription(this, PopupMedia?.Type == PopupMediaType.Image ? null : altText);
            // A recycled chart can leave an unnamed wrapper peer after its description is cleared.
            AutomationProperties.SetIsInAccessibleTree(this, PopupMedia is not null && PopupMedia.Type != PopupMediaType.Image);
#elif __IOS__ || __ANDROID__
            // Name the image or image link, not an additional media wrapper around it.
            bool isChart = PopupMedia is not null && PopupMedia.Type != PopupMediaType.Image;
            SemanticProperties.SetDescription(this, isChart ? altText : null);
            AutomationProperties.SetIsInAccessibleTree(this, isChart);
#else
            SemanticProperties.SetDescription(this, altText);
#endif
#endif
        }

        private string? GetAltText()
        {
            if (!string.IsNullOrWhiteSpace(PopupMedia?.AlternativeText))
                return PopupMedia.AlternativeText;
            if (!string.IsNullOrWhiteSpace(PopupMedia?.Title))
                return PopupMedia.Title;
            if (!string.IsNullOrWhiteSpace(PopupMedia?.Caption))
                return PopupMedia.Caption;
            return null;
        }

#if MAUI && __ANDROID__
        internal static Uri? GetImageLink(PopupMedia? media) =>
            media?.Type == PopupMediaType.Image && Uri.TryCreate(media.Value?.LinkUrl, UriKind.Absolute, out var uri) ? uri : null;

        internal static bool OpenImageLink(PopupMedia? media)
        {
            if (GetImageLink(media) is not { } uri)
                return false;
            _ = Launcher.LaunchUriAsync(uri);
            return true;
        }
#endif

        // Also used for embedded images in TextPopupElement views
        internal static bool TryCreateImageSource(string? sourceUri, out ImageSource? source, bool ignoreImageCache = false)
        {
            if (sourceUri != null && sourceUri.StartsWith("data:image/"))
            {
                // might be base64
                var idx = sourceUri.IndexOf(";base64,");
                if (idx > 11 && sourceUri.Length > idx + 8)
                {
                    try
                    {
                        var base64data = sourceUri.Substring(idx + 8);
                        var data = Convert.FromBase64String(base64data);
#if MAUI
                        var newSource = new StreamImageSource { Stream = (token) => Task.FromResult<Stream>(new MemoryStream(data)) };
#elif WPF
                        var newSource = new BitmapImage();
                        newSource.BeginInit();
                        newSource.StreamSource = new MemoryStream(data);
                        newSource.EndInit();
#else
                        var newSource = new BitmapImage();
                        newSource.SetSource(new MemoryStream(data).AsRandomAccessStream());
#endif
                        source = newSource;
                        return true;
                    }
                    catch { }
                }
            }
            else if (Uri.TryCreate(sourceUri, UriKind.Absolute, out Uri? result))
            {
#if MAUI
                source = new RuntimeStreamImageSource(result);
#else
                if (ignoreImageCache)
                {
                    var newSource = new BitmapImage();
#if WPF
                    newSource.BeginInit();
                    newSource.CacheOption = BitmapCacheOption.OnLoad; // Load the image into memory
#endif
                    newSource.CreateOptions = BitmapCreateOptions.IgnoreImageCache; // Disable caching
                    newSource.UriSource = result;
#if WPF
                    newSource.EndInit();
#endif
                    source = newSource;
                }
                else
                {
                    source = new BitmapImage(result);
                }
#endif
                return true;
            }
            source = null;
            return false;
        }

        private void OnViewLoaded(object? sender,
#if WINDOWS_XAML
            RoutedEventArgs
#else
            EventArgs
#endif
            e)
        {
            if (PopupMedia?.Type == PopupMediaType.Image)
            {
#if WPF || WINUI
                UpdateImage();
#endif
                StartRefreshTimer(PopupMedia.ImageRefreshInterval);
            }
#if WINUI
            UpdateFlipViewItemAutomationName(GetAltText());
#elif MAUI && WINDOWS
            if (PopupMedia?.Type == PopupMediaType.Image && Content is Image image)
                UpdateImageAccessibility(image);
#endif
        }

#if WINUI
        // When hosted inside the media FlipView, the FlipViewItem container is a separate automation element
        // from this view, with its own default peer that falls back to the raw PopupMedia data item's
        // ToString() when no explicit Name is set. Called both from UpdateAltText() (covers a recycled,
        // already-loaded container getting a new PopupMedia) and from OnViewLoaded (covers first load, since
        // the property-changed callback that drives UpdateAltText() fires before this view is actually attached
        // to the visual tree - confirmed live: VisualTreeHelper.GetParent(this) is still null at that point,
        // so the ancestor walk below only succeeds once this method also runs from Loaded).
        private void UpdateFlipViewItemAutomationName(string? altText)
        {
            var ancestor = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(this);
            while (ancestor != null && ancestor is not Microsoft.UI.Xaml.Controls.FlipViewItem)
            {
                ancestor = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(ancestor);
            }
            if (ancestor is Microsoft.UI.Xaml.Controls.FlipViewItem flipViewItem)
            {
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetAccessibilityView(flipViewItem, Microsoft.UI.Xaml.Automation.Peers.AccessibilityView.Raw);
                var oldName = Microsoft.UI.Xaml.Automation.AutomationProperties.GetName(flipViewItem);
                var newName = altText ?? string.Empty;
                Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(flipViewItem, newName);

                //// FlipViewItem's own automation peer can cache its Name (from the raw data item's ToString())
                //// before this ever runs, and won't re-query AutomationProperties.Name on its own - explicitly
                //// notify UIA that it changed so Narrator picks up the new value instead of the stale cached one.
                var peer = Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer.FromElement(flipViewItem)
                    ?? Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer.CreatePeerForElement(flipViewItem);
                peer?.RaisePropertyChangedEvent(Microsoft.UI.Xaml.Automation.AutomationElementIdentifiers.NameProperty, oldName, newName);
            }
        }
#endif

        private void OnViewUnloaded(object? sender,
#if WINDOWS_XAML
            RoutedEventArgs
#else
            EventArgs
#endif
            e)
        {
            StopRefreshTimer();
#if WPF || WINUI
            _imageLoader.Cancel();
#endif
#if MAUI && WINDOWS
            DisconnectImage();
#endif
        }

        private void StartRefreshTimer(TimeSpan interval)
        {
            if (interval <= TimeSpan.Zero)
                return;

            // Stop any existing timer to avoid double-instantiation
            StopRefreshTimer();

            // Initialize and start a new timer
#if MAUI
            _refreshTimer = Dispatcher.CreateTimer();
            _refreshTimer.IsRepeating = true;
#else
            _refreshTimer = new DispatcherTimer();
#endif
            _refreshTimer.Tick += OnRefreshTimerElapsed;
            _refreshTimer.Interval = interval;
            _refreshTimer.Start();
        }

        private void StopRefreshTimer()
        {
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Tick -= OnRefreshTimerElapsed;
                _refreshTimer = null;
            }
        }

        private void OnRefreshTimerElapsed(object? sender, object e)
        {
            UpdateImage();
        }
    }
}