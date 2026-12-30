using DKH.ProductCatalogService.Contracts.ProductCatalog.Api.CatalogManagement.v1;
using DKH.SearchService.Contracts.Filters;
using DKH.SearchService.Contracts.Search.Api.ProductSearch.v1;
using DKH.StorefrontService.Contracts.Storefront.Api.StorefrontCatalogManagement.v1;

namespace DKH.McpGateway.Application.Tools.StorefrontPublic;

/// <summary>
/// MCP tool — public storefront namespace.
/// Full-text product search restricted to this storefront's catalogs. Requires a Scope.Storefront
/// API key; the catalog filter is always populated from the caller's storefront, so a search can
/// never span other tenants (ADR-060 isolation). For multi-catalog storefronts each catalog is
/// searched and the hits are concatenated (single-catalog storefronts keep exact relevance order).
/// </summary>
[McpServerToolType]
[StorefrontPublicTool]
public static class StorefrontSearchProductsTool
{
    [McpServerTool(Name = "storefront_search_products"), Description(
        "Search products within this storefront's catalogs. Requires a storefront-scoped API key.")]
    public static async Task<string> ExecuteAsync(
        IApiKeyContext apiKeyContext,
        IStorefrontMcpGate gate,
        StorefrontCatalogManagementService.StorefrontCatalogManagementServiceClient storefrontCatalogClient,
        CatalogManagementService.CatalogManagementServiceClient catalogClient,
        ProductSearchService.ProductSearchServiceClient searchClient,
        [Description("Search query text")] string query,
        [Description("Language code (e.g. 'en', 'ru')")] string? languageCode = null,
        [Description("Page size (max 100)")] int pageSize = 20,
        [Description("Enable semantic (vector) search for natural-language queries like 'smoky oolong with caramel'")] bool semanticSearch = false,
        CancellationToken cancellationToken = default)
    {
        var catalogSeoNames = await StorefrontScope.ResolveCatalogSeoNamesAsync(
            apiKeyContext, gate, storefrontCatalogClient, catalogClient, languageCode ?? "ru", cancellationToken);

        pageSize = Math.Clamp(pageSize, 1, 100);

        var responses = await StorefrontScope.ForEachCatalogBoundedAsync(
            catalogSeoNames,
            (catalogSeoName, ct) =>
            {
                var filterBy = TypesenseFilterBuilder.Create()
                    .CatalogSeo(catalogSeoName)
                    .LanguageCode(languageCode)
                    .Build();

                return ScopedProductSearch.ExecuteAsync(
                    searchClient, query, filterBy, 1, pageSize, semanticSearch, ct);
            },
            cancellationToken);

        var totalFound = 0L;
        var projectedCapacity = Math.Min(pageSize, responses.Sum(static r => r.Products.Count));
        List<object> products = [with(capacity: projectedCapacity)];
        foreach (var response in responses)
        {
            totalFound += response.Found;
            if (products.Count < pageSize)
            {
                var remaining = pageSize - products.Count;
                foreach (var product in response.Products.Take(remaining))
                {
                    products.Add(ProductSearchProjection.Create(product));
                }
            }
        }

        var result = new
        {
            totalCount = totalFound,
            pageSize,
            products,
        };

        return JsonSerializer.Serialize(result, McpJsonDefaults.Options);
    }
}
