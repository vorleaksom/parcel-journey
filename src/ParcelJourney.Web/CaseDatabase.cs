using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using ParcelJourney.Core.Detective;

namespace ParcelJourney.Web;

// SQLite in the browser. It is downloaded only when somebody opens a case.
public class CaseDatabase
{
    private readonly IJSRuntime _js;
    private IJSObjectReference? _module;

    public CaseDatabase(IJSRuntime js)
    {
        _js = js;
    }

    public async Task<bool> OpenAsync(DetectiveCase detectiveCase)
    {
        try
        {
            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", "./js/database.js");
            await _module.InvokeVoidAsync("open", detectiveCase.SetupSql);

            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }

    public async Task<QueryResult> QueryAsync(string sql)
    {
        // Phone keyboards write curly quotes, and SQL only knows straight ones
        var cleanSql = sql.Replace('‘', '\'').Replace('’', '\'');

        return await _module!.InvokeAsync<QueryResult>("query", cleanSql);
    }

    public async Task InsertAsync(ElementReference input, string word)
    {
        await _module!.InvokeVoidAsync("insert", input, word);
    }

    public async Task ShowAsync(string selector)
    {
        await _module!.InvokeVoidAsync("show", selector);
    }
}
