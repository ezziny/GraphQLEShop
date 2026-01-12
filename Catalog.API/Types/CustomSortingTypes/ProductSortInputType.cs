using System;
using HotChocolate.Data.Sorting;

namespace eShop.Catalog.Types.CustomSortingTypes;

public class ProductSortInputType : SortInputType<Product>
{
    protected override void Configure(ISortInputTypeDescriptor<Product> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(p => p.Name);
        descriptor.Field(p => p.Price);
        descriptor.Field(p => p.Brand).Type<BrandSortInputType>();
        descriptor.Field(p => p.Type).Type<TypeSortInputType>();
    }
}
public class BrandSortInputType : SortInputType<Brand>
{
    protected override void Configure(ISortInputTypeDescriptor<Brand> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(p => p.Name);
    }
}
public class TypeSortInputType : SortInputType<Type>
{
    protected override void Configure(ISortInputTypeDescriptor<Type> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(p => p.Name);
    }
}
