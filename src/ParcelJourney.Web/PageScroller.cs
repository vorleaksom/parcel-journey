using Microsoft.JSInterop;

namespace ParcelJourney.Web;

public class PageScroller
{
    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;

    public PageScroller(IJSRuntime js)
    {
        _js = js;
    }

    public async Task ShowAsync(string selector)
    {
        try
        {
            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", "./js/scroll.js");
            await _module.InvokeVoidAsync("show", selector);
        }
        catch (JSException)
        {
            // The game also works without scrolling
        }
    }
}
