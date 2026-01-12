using System;
using eShop.Catalog.Services;

namespace eShop.Catalog.Types.Nodes;

[ObjectType<ProductType>]
public static partial class ProductTypeNode
{
    static partial void Configure(IObjectTypeDescriptor<ProductType> descriptor)
    {
        descriptor
        .Ignore(t => t.Products);
    }

    [UsePaging]
    [GraphQLName("products")] 
    public static IQueryable<Product> GetTypeProducts(ProductService productService, [Parent] ProductType productType)
    {
        return productService.GetProductsQuery().Where(p => p.TypeId == productType.Id);
    }
}
