using System;
namespace eShop.Catalog.Data.DataLoaders; 

internal static partial class ProductTypeDataLoader
{
    [DataLoader]
    internal static async Task<IReadOnlyDictionary<int, ProductType>> GetProductTypesByIdAsync(
        IReadOnlyList<int> keys,
        CatalogContext context,
        CancellationToken cancellationToken)
    =>
        await context.ProductTypes.Where(x => keys.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);

    [DataLoader]
    internal static async Task<IReadOnlyDictionary<string, ProductType>> GetProductTypesByNameAsync(
        IReadOnlyList<string> keys,
        CatalogContext context,
        CancellationToken cancellationToken)
    =>
        await context.ProductTypes.Where(x => keys.Contains(x.Name)).ToDictionaryAsync(x => x.Name, cancellationToken);
}
