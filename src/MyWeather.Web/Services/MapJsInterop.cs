using Microsoft.JSInterop;

namespace MyWeather.Web.Services;

public sealed class MapJsInterop(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private IJSObjectReference? _module;

    public async Task InitializeAsync(
        string elementId,
        double latitude,
        double longitude,
        string label,
        string loadingText,
        DotNetObjectReference<object> dotNetRef)
    {
        try
        {
            _module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/mapInterop.js");
            await _module.InvokeVoidAsync("initMap", elementId, latitude, longitude, label, loadingText, dotNetRef);
        }
        catch (JSDisconnectedException)
        {
        }
        catch (TaskCanceledException)
        {
        }
    }

    public async Task SetLocationAsync(double latitude, double longitude, string label)
    {
        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("setLocation", latitude, longitude, label);
            }
            catch (JSDisconnectedException)
            {
            }
            catch (TaskCanceledException)
            {
            }
        }
    }

    public async Task UpdatePopupAsync(string label)
    {
        if (_module is not null)
        {
            try
            {
                await _module.InvokeVoidAsync("updatePopup", label);
            }
            catch (JSDisconnectedException)
            {
            }
            catch (TaskCanceledException)
            {
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        var module = _module;
        _module = null;

        if (module is not null)
        {
            try
            {
                await module.InvokeVoidAsync("disposeMap");
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            catch (TaskCanceledException)
            {
            }
        }
    }
}
