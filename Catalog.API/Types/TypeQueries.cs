using System;
using eShop.Catalog.Services;

namespace eShop.Catalog.Types;
[QueryType]
public static class TypeQueries
{
    [UsePaging]
    public static IQueryable<ProductType> GetTypes(ProductTypeService productTypeService)
    {
        return productTypeService.GetProductTypesQuery();
    }

    public static Task<ProductType?> GetTypeById(ProductTypeService productTypeService, int id, CancellationToken cancellationToken)
    {
        return productTypeService.GetProductTypeByIdAsync(id, cancellationToken);
    }
}
