using System.Runtime.CompilerServices;
using eShop.Catalog.Data.DataLoaders;
using HotChocolate.Types.Pagination;

namespace eShop.Catalog.Services;

public sealed class ProductService(
    CatalogContext context,
    IProductsByIdDataLoader productById)
{
    public async Task<Product?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        => await productById.LoadAsync(id, cancellationToken);

    public IQueryable<Product> GetProductsQuery()
    {
        return context.Products.AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id);
    }
    
}
