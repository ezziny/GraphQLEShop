using System;
using eShop.Catalog.Services;

namespace eShop.Catalog.Types;

[QueryType]
public static class BrandQueries
{
    [UsePaging]
    public static IQueryable<Brand> GetBrands(BrandService brandService)
    {
        return brandService.GetBrandsQuery();
    }

    public static Task<Brand?> GetBrandById(BrandService brandService, int id, CancellationToken cancellationToken)
    {
        return brandService.GetBrandByIdAsync(id, cancellationToken);
    }
}
