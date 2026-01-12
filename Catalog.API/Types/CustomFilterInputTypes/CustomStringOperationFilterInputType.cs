using System;
using HotChocolate.Data.Filters;

namespace eShop.Catalog.Types.CustomFilterInputTypes;

public class CustomStringOperationFilterInputType:StringOperationFilterInputType
{
    protected override void Configure(IFilterInputTypeDescriptor descriptor)
    {
        descriptor.Operation(DefaultFilterOperations.Equals).Type<StringType>();
        descriptor.Operation(DefaultFilterOperations.NotEquals).Type<StringType>();
    }
}
