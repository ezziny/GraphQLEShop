using System;
namespace eShop.Catalog.Data.DataLoaders; 

internal static partial class ProductDataLoader
{
    [DataLoader]
    internal static async Task<IReadOnlyDictionary<int, Product>> GetProductsByIdAsync(
        IReadOnlyList<int> keys,
        CatalogContext context,
        CancellationToken cancellationToken)
    =>
        await context.Products.Where(x => keys.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);
}
