#if WPF || WINUI || MAUI
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
#if WPF
using System.Windows.Media.Imaging;
#elif WINUI
using Microsoft.UI.Xaml.Media.Imaging;
#endif
#if MAUI
using Esri.ArcGISRuntime.Toolkit.Maui.Primitives;
using Esri.ArcGISRuntime.UI;
#else
using Esri.ArcGISRuntime.Toolkit.Primitives;
#endif

namespace Esri.ArcGISRuntime.Toolkit.Internal
{
    /// <summary>
    /// Loads popup images using the SDK HTTP configuration and manages pending downloads.
    /// </summary>
    internal sealed class PopupImageLoader
    {
        private static readonly HttpClient ImageHttpClient = new(new Http.ArcGISHttpMessageHandler());
        private CancellationTokenSource? _imageLoadCancellation;
        private string? _imageSourceUrl;
        public event Action<bool>? ImageErrorChanged;
        public event Action? ImageLoaded;

        public void UpdateSource(Image image, string? sourceUrl, bool refresh)
        {
            if (string.IsNullOrEmpty(sourceUrl))
            {
                Cancel(clearSource: true);
                image.Source = null;
                ImageErrorChanged?.Invoke(false);
                return;
            }
                        
            if (_imageSourceUrl == sourceUrl && (!refresh || _imageLoadCancellation != null))
                return;

            Cancel();
            ImageErrorChanged?.Invoke(false);
            if (Uri.TryCreate(sourceUrl, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                // Keep the decoded image visible while a refresh is loading.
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
                var loaded = PopupMediaView.TryCreateImageSource(sourceUrl, out var source, refresh);
                image.Source = source;
                ImageErrorChanged?.Invoke(!loaded);
                if (loaded)
                    ImageLoaded?.Invoke();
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
                // Use the SDK's HTTP configuration and identifiable User-Agent.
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
#if WPF
                var source = new BitmapImage();
                source.BeginInit();
                source.CacheOption = BitmapCacheOption.OnLoad;
                source.StreamSource = buffer;
                source.EndInit();
                source.Freeze();
                await InvokeAsync(image, () =>
                {
                    if (_imageLoadCancellation == cancellation && !cancellation.IsCancellationRequested)
                    {
                        image.Source = source;
                        ImageErrorChanged?.Invoke(false);
                        ImageLoaded?.Invoke();
                    }
                });
#elif WINUI
                await InvokeAsync(image, async () =>
                {
                    if (_imageLoadCancellation != cancellation || cancellation.IsCancellationRequested)
                        return;
                    var source = new BitmapImage();
                    using var randomAccessStream = buffer.AsRandomAccessStream();
                    await source.SetSourceAsync(randomAccessStream).AsTask(cancellation.Token);
                    if (_imageLoadCancellation == cancellation && !cancellation.IsCancellationRequested)
                    {
                        image.Source = source;
                        ImageErrorChanged?.Invoke(false);
                        ImageLoaded?.Invoke();
                    }
                });
#elif MAUI
                var runtimeImage = new RuntimeImage(buffer.ToArray());
                await runtimeImage.LoadAsync();
                if (runtimeImage.LoadError is Exception loadError)
                    throw loadError;
                var source = await Esri.ArcGISRuntime.Maui.RuntimeImageExtensions.ToImageSourceAsync(runtimeImage);
                await InvokeAsync(image, () =>
                {
                    if (_imageLoadCancellation == cancellation && !cancellation.IsCancellationRequested)
                    {
                        image.Source = source;
                        ImageErrorChanged?.Invoke(false);
                        ImageLoaded?.Invoke();
                    }
                });
#endif
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (Exception ex) when (ex is ArcGISServerException || ex is HttpRequestException || ex is IOException || ex is NotSupportedException || ex is ArgumentException || ex is OperationCanceledException
#if WPF
                || ex is FileFormatException
#elif WINUI
                || ex is System.Runtime.InteropServices.COMException
#elif MAUI
                || ex is ArcGISRuntimeException || ex is InvalidOperationException
#endif
                )
            {
                await InvokeAsync(image, () =>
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
                await InvokeAsync(image, () =>
                {
                    if (_imageLoadCancellation == cancellation)
                        _imageLoadCancellation = null;
                });
                cancellation.Dispose();
            }
        }

        private static Task InvokeAsync(Image image, Action action) =>
            InvokeAsync(image, () =>
            {
                action();
                return Task.CompletedTask;
            });

        private static Task InvokeAsync(Image image, Func<Task> action)
        {
#if WPF
            return image.Dispatcher.InvokeAsync(action).Task.Unwrap();
#elif WINUI
            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            if (!image.DispatcherQueue.TryEnqueue(async () =>
            {
                try
                {
                    await action();
                    completion.SetResult(true);
                }
                catch (Exception ex)
                {
                    completion.SetException(ex);
                }
            }))
            {
                completion.SetException(new InvalidOperationException("The popup image dispatcher is unavailable."));
            }
            return completion.Task;
#elif MAUI
            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            if (image.Dispatcher.IsDispatchRequired)
            {
                if (!image.Dispatcher.Dispatch(() =>
                {
                    try
                    {
                        action().GetAwaiter().GetResult();
                        completion.SetResult(true);
                    }
                    catch (Exception ex)
                    {
                        completion.SetException(ex);
                    }
                }))
                {
                    completion.SetException(new InvalidOperationException("The popup image dispatcher is unavailable."));
                }
            }
            else
            {
                try
                {
                    action().GetAwaiter().GetResult();
                    completion.SetResult(true);
                }
                catch (Exception ex)
                {
                    completion.SetException(ex);
                }
            }
            return completion.Task;
#endif
        }
    }
}
#endif
