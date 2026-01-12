using System;
using System.Net.NetworkInformation;
using eShop.Catalog.Services;

namespace eShop.Catalog.Types.Nodes;

[ObjectType<Product>]
public static partial class ProductNode
{
    static partial void Configure(IObjectTypeDescriptor<Product> descriptor)
    {
        descriptor
        .Ignore(t => t.AddStock(default))
        .Ignore(t => t.TypeId)
        .Ignore(t => t.BrandId)
        .Ignore(t => t.RemoveStock(default))
        ;
    }
    public static async Task<Brand?> GetBrandAsync(BrandService brandService, [Parent] Product product, CancellationToken cancellationToken)
     => await brandService.GetBrandByIdAsync(product.BrandId, cancellationToken);
    
    public static async Task<ProductType?> GetTypeAsync(ProductTypeService productTypeService, [Parent] Product product, CancellationToken cancellationToken)
     => await productTypeService.GetProductTypeByIdAsync(product.TypeId, cancellationToken);
}
