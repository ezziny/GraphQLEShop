using System.Runtime.CompilerServices;
using eShop.Catalog.Data.DataLoaders;
using HotChocolate.Types.Pagination;
namespace eShop.Catalog.Services;

public sealed class BrandService(
    CatalogContext context,
    IBrandsByIdDataLoader brandById,
    IBrandsByNameDataLoader brandByName)
{
    public async Task<Brand?> GetBrandByIdAsync(int id, CancellationToken cancellationToken = default)
        => await brandById.LoadAsync(id,cancellationToken);
    
    public async Task<Brand?> GetBrandByNameAsync(string name, CancellationToken cancellationToken = default)
        => await brandByName.LoadAsync(name, cancellationToken);
    public IQueryable<Brand> GetBrandsQuery()
    {
        return context.Brands.AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id);
    }
}
