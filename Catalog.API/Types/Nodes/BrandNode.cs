using System;
using eShop.Catalog.Services;

namespace eShop.Catalog.Types.Nodes;

[ObjectType<Brand>]
public static partial class BrandNode
{
    static partial void Configure(IObjectTypeDescriptor<Brand> descriptor)
    {
        descriptor
        .Ignore(t => t.Products);
    }

    [UsePaging]
    [GraphQLName("products")]
    public static IQueryable<Product> GetBrandProducts(ProductService productService, [Parent] Brand brand)
    {
        return productService.GetProductsQuery().Where(p => p.BrandId == brand.Id);
    }
}
