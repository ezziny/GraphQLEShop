using eShop.Catalog.Types.CustomFilterInputTypes;
using eShop.Catalog.Types.CustomSortingTypes;
using HotChocolate.Execution.Configuration;

public static class CustomIRequestExecutorBuilderExtension
{
    public static IRequestExecutorBuilder AddMySpecs(this IRequestExecutorBuilder builder)
    {
        builder
    .AddProjections()
    .AddEzzTypes()
    .ModifyPagingOptions(o =>
    {
        o.AllowBackwardPagination = false;
        o.DefaultPageSize = 5;
        o.MaxPageSize = 10;
    })
    .AddFiltering(o =>
    {
        o.AddDefaults()
        .BindRuntimeType<string, CustomStringOperationFilterInputType>()
        ;

    })
    .AddSorting()
    .AddPagingArguments()

    ;
        return builder;
    }
}