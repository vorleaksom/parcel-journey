using Microsoft.AspNetCore.Components;

namespace ParcelJourney.Web;

// Blazor does not know this browser event by itself
[EventHandler("onanimationend", typeof(EventArgs))]
public static class EventHandlers
{
}
