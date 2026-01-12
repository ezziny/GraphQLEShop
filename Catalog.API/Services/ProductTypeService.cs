using System.Runtime.CompilerServices;
using eShop.Catalog.Data.DataLoaders;
using HotChocolate.Types.Pagination;

namespace eShop.Catalog.Services;

public sealed class ProductTypeService(
    CatalogContext context,
    IProductTypesByIdDataLoader productTypeById,
    IProductTypesByNameDataLoader productTypeByName)
{
    public async Task<ProductType?> GetProductTypeByIdAsync(int id, CancellationToken cancellationToken = default)
        => await productTypeById.LoadAsync(id, cancellationToken);

    public async Task<ProductType?> GetProductTypeByNameAsync(string name, CancellationToken cancellationToken = default)
        => await productTypeByName.LoadAsync(name, cancellationToken);

    public IQueryable<ProductType> GetProductTypesQuery()
    {
        return context.ProductTypes.AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id);
    }
}
