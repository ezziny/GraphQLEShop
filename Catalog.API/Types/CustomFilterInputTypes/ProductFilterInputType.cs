using System;
using HotChocolate.Data.Filters;

namespace eShop.Catalog.Types.CustomFilterInputTypes;

public class ProductFilterInputType : FilterInputType<Product>
{
    protected override void Configure(IFilterInputTypeDescriptor<Product> descriptor)
    {
        descriptor.BindFieldsExplicitly();
        descriptor.Field(f => f.Name);
        descriptor.Field(f => f.Id);
    }
}
