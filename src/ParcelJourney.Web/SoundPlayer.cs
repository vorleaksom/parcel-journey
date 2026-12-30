using Microsoft.JSInterop;

namespace ParcelJourney.Web;

public class SoundPlayer
{
    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;

    public SoundPlayer(IJSRuntime js)
    {
        _js = js;
    }

    public bool IsOn { get; private set; }

    // Phones only allow sound that starts directly from a tap, so the file is loaded before it
    public async Task LoadAsync()
    {
        try
        {
            _module = await _js.InvokeAsync<IJSObjectReference>("import", "./js/sounds.js");
        }
        catch (JSException)
        {
            // The game also works without sound
        }
    }

    public async Task ToggleAsync()
    {
        IsOn = !IsOn;

        await PlayAsync(Sound.Meow);
    }

    public async Task PlayAsync(Sound sound)
    {
        if (!IsOn || _module == null)
        {
            return;
        }

        try
        {
            await _module.InvokeVoidAsync("play", sound.ToString());
        }
        catch (JSException)
        {
            // The game also works without sound
        }
    }
}
