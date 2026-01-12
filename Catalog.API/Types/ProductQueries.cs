using System;
using System.Reflection.Metadata.Ecma335;
using eShop.Catalog.Services;
using HotChocolate.Types.Pagination;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace eShop.Catalog.Types;

[QueryType]
public static class ProductQueries
{
    [UsePaging]
    public static IQueryable<Product> GetProducts(ProductService productService)
    {
        return productService.GetProductsQuery();
    }
    public static Task<Product?> GetProductById(ProductService productService,int id, CancellationToken cancellationToken){
        return productService.GetProductByIdAsync(id, cancellationToken);
    }
    
}
