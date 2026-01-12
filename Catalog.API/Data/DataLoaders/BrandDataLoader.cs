using System;
namespace eShop.Catalog.Data.DataLoaders; 

internal static partial class BrandDataLoader
{
    [DataLoader]
    internal static async Task<IReadOnlyDictionary<int, Brand>> GetBrandsByIdAsync(
        IReadOnlyList<int> keys,
        CatalogContext context,
        CancellationToken cancellationToken)
    =>
        await context.Brands.Where(x => keys.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);

    [DataLoader]
    internal static async Task<IReadOnlyDictionary<string, Brand>> GetBrandsByNameAsync(
        IReadOnlyList<string> keys,
        CatalogContext context,
        CancellationToken cancellationToken)
    =>
        await context.Brands.Where(x => keys.Contains(x.Name)).ToDictionaryAsync(x => x.Name, cancellationToken);
    
}
