using System;
using System.Collections.Generic;
using System.Composition;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Plugin.Kbarr.Services;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Model.Configuration;
using MediaBrowser.Model.Search;

namespace Jellyfin.Plugin.Kbarr.Search;

/// <summary>
/// Search provider that queries kbarr for anime titles and returns matching Jellyfin library items as search results.
/// </summary>
[Export(typeof(MediaBrowser.Controller.Library.ISearchProvider))]
[Export(typeof(MediaBrowser.Controller.Library.IExternalSearchProvider))]
public class KbarrSearchProvider : MediaBrowser.Controller.Library.IExternalSearchProvider
{
    private readonly ILibraryManager? _libraryManager;
    private readonly KbarrApiService _kbarrService;

    [ImportingConstructor]
    public KbarrSearchProvider(ILibraryManager? libraryManager = null)
    {
        _libraryManager = libraryManager;
        _kbarrService = new KbarrApiService();
    }

    /// <summary>
    /// Gets the name of the search provider.
    /// </summary>
    public string Name => "Kbarr";

    /// <summary>
    /// Gets the type of metadata plugin.
    /// </summary>
    public MetadataPluginType Type => MetadataPluginType.SearchProvider;

    /// <summary>
    /// Gets the priority of this search provider relative to others.
    /// </summary>
    public int Priority => 100;

    /// <summary>
    /// Determines whether this provider can handle the given search query.
    /// </summary>
    public bool CanSearch(SearchProviderQuery query)
    {
        return !string.IsNullOrWhiteSpace(query.SearchTerm);
    }

    /// <summary>
    /// Searches kbarr for anime matching the given query and returns matching library items.
    /// </summary>
    public async IAsyncEnumerable<SearchResult> SearchAsync(
        SearchProviderQuery query,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            yield break;
        }

        List<SearchResult> results;
        try
        {
            // 1. Search kbarr for titles matching the query
            var kbarrResults = await _kbarrService.SearchAsync(query.SearchTerm, cancellationToken);

            // 2. For each kbarr result, find matching library items by name
            results = new List<SearchResult>();
            foreach (var kbarrResult in kbarrResults)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var libraryItems = _libraryManager.GetItemList(new InternalItemsQuery
                {
                    SearchTerm = kbarrResult.Title,
                    Limit = 5
                });

                foreach (var item in libraryItems)
                {
                    results.Add(new SearchResult
                    {
                        ItemId = item.Id,
                        Score = 90
                    });
                }
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Trace.WriteLine($"Kbarr search error: {ex.Message}");
            results = new List<SearchResult>();
        }

        foreach (var result in results)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return result;
        }
    }

    /// <summary>
    /// Base interface implementation required by ISearchProvider.
    /// Delegates to the async-enumerable overload used by Jellyfin for external providers.
    /// </summary>
    async Task<IReadOnlyList<SearchResult>> ISearchProvider.SearchAsync(
        SearchProviderQuery query,
        CancellationToken cancellationToken)
    {
        var results = new List<SearchResult>();
        await foreach (var result in SearchAsync(query, cancellationToken).ConfigureAwait(false))
        {
            results.Add(result);
        }
        return results;
    }
}
