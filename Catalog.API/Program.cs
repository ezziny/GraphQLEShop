using System.Runtime.Intrinsics.X86;
using eShop.Catalog.Services;
using HotChocolate.Data.Filters;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDbContext<CatalogContext>(
        o => o.UseNpgsql(builder.Configuration.GetConnectionString("CatalogDB")));

builder.Services
    .AddMigration<CatalogContext, CatalogContextSeed>();

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<BrandService>();
builder.Services.AddScoped<ProductTypeService>();

builder.Services
    .AddGraphQLServer()
    .AddMySpecs()
    ;
    
var app = builder.Build();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);
