using Microsoft.JSInterop;
using ParcelJourney.Core;
using ParcelJourney.Core.Customs;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Web;

// Keeps the badges in the visitor's own browser
public class ProgressStore
{
    private const string BadgesKey = "parcel-journey-badges";
    private const string ProblemsKey = "parcel-journey-problems";

    private readonly IJSRuntime _js;
    private PlayerProgress? _progress;

    public ProgressStore(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<PlayerProgress> LoadAsync()
    {
        _progress ??= new PlayerProgress(await ReadAsync(BadgesKey), await ReadAsync(ProblemsKey));

        return _progress;
    }

    public async Task<IReadOnlyList<Badge>> AddJourneyAsync(Journey journey)
    {
        var progress = await LoadAsync();
        var newBadges = progress.AddJourney(journey);
        await SaveAsync(progress);

        return newBadges;
    }

    public async Task<IReadOnlyList<Badge>> AddChecklistAsync(DocumentChecklist checklist)
    {
        var progress = await LoadAsync();
        var newBadges = progress.AddChecklist(checklist);
        await SaveAsync(progress);

        return newBadges;
    }

    public async Task<IReadOnlyList<Badge>> AddCaseAsync(Investigation investigation)
    {
        var progress = await LoadAsync();
        var newBadges = progress.AddCase(investigation);
        await SaveAsync(progress);

        return newBadges;
    }

    private async Task<string[]> ReadAsync(string key)
    {
        try
        {
            var text = await _js.InvokeAsync<string?>("localStorage.getItem", key);

            return text?.Split('\n') ?? [];
        }
        catch (JSException)
        {
            // Some browsers block saving, so the badges last until the page closes
            return [];
        }
    }

    private async Task SaveAsync(PlayerProgress progress)
    {
        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", BadgesKey, string.Join('\n', progress.BadgeNames));
            await _js.InvokeVoidAsync("localStorage.setItem", ProblemsKey, string.Join('\n', progress.ProblemTitles));
        }
        catch (JSException)
        {
            // See ReadAsync
        }
    }
}
