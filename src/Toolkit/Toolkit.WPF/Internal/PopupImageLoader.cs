using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows.Media.Imaging;
using Esri.ArcGISRuntime.Toolkit.Primitives;

namespace Esri.ArcGISRuntime.Toolkit.Internal
{
    /// <summary>
    /// Loads WPF popup images using the SDK HTTP configuration and manages pending downloads.
    /// </summary>
    internal sealed class PopupImageLoader
    {
        private static readonly HttpClient ImageHttpClient = new(new Http.ArcGISHttpMessageHandler());
        private CancellationTokenSource? _imageLoadCancellation;
        private string? _imageSourceUrl;
        public event Action<bool>? ImageErrorChanged;

        public void UpdateSource(Image image, string? sourceUrl, bool refresh)
        {
            ImageErrorChanged?.Invoke(false);
            if (string.IsNullOrEmpty(sourceUrl))
            {
                _imageSourceUrl = null;
                image.Source = null;
                return;
            }
            if (_imageSourceUrl == sourceUrl && (!refresh || _imageLoadCancellation != null))
                return;

            sourceUrl = sourceUrl + "g";
            Cancel();
            if (Uri.TryCreate(sourceUrl, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                // Keep the decoded image during refreshes, rather than displaying WPF's download placeholder.
                if (_imageSourceUrl != sourceUrl)
                    image.Source = null;
                _imageSourceUrl = sourceUrl;
                var cancellation = new CancellationTokenSource();
                _imageLoadCancellation = cancellation;
                _ = LoadRemoteImageAsync(image, uri, refresh, cancellation);
            }
            else
            {
                _imageSourceUrl = null;
                if (PopupMediaView.TryCreateImageSource(sourceUrl, out var source, refresh))
                    image.Source = source;
            }
        }

        public void Cancel(bool clearSource = false)
        {
            if (_imageLoadCancellation != null)
            {
                _imageLoadCancellation.Cancel();
                _imageLoadCancellation = null;
                _imageSourceUrl = null;
            }
            if (clearSource)
                _imageSourceUrl = null;
        }

        private async Task LoadRemoteImageAsync(Image image, Uri uri, bool refresh, CancellationTokenSource cancellation)
        {
            try
            {
                // Use the SDK's HTTP configuration and identifiable User-Agent, not WPF's legacy web request.
                using var request = new HttpRequestMessage(HttpMethod.Get, uri);
                if (refresh)
                    request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true };
                using var response = await ImageHttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellation.Token).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();
                using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                using var buffer = new MemoryStream();
                await stream.CopyToAsync(buffer, 81920, cancellation.Token).ConfigureAwait(false);
                cancellation.Token.ThrowIfCancellationRequested();
                buffer.Position = 0;
                var source = new BitmapImage();
                source.BeginInit();
                source.CacheOption = BitmapCacheOption.OnLoad;
                source.StreamSource = buffer;
                source.EndInit();
                source.Freeze();
                await image.Dispatcher.InvokeAsync(() =>
                {
                    if (_imageLoadCancellation == cancellation && !cancellation.IsCancellationRequested)
                        image.Source = source;
                });
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (Exception ex) when (ex is ArcGISServerException || ex is HttpRequestException || ex is IOException || ex is NotSupportedException || ex is FileFormatException || ex is OperationCanceledException)
            {
                await image.Dispatcher.InvokeAsync(() =>
                {
                    if (_imageLoadCancellation == cancellation)
                    {
                        _imageSourceUrl = null;
                        System.Diagnostics.Debug.WriteLine($"ArcGIS Toolkit - Error loading popup image: {ex}");
                        ImageErrorChanged?.Invoke(true);
                    }
                });
            }
            finally
            {
                await image.Dispatcher.InvokeAsync(() =>
                {
                    if (_imageLoadCancellation == cancellation)
                        _imageLoadCancellation = null;
                });
                cancellation.Dispose();
            }
        }
    }
}
