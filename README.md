# eShop GraphQL Application

> **This project is currently under construction and not ready for production use. (you can tell if you have 3 braincells still active)**

## Overview

This is a GraphQL-based eShop application built with ASP.NET Core and Hot Chocolate GraphQL server.

## Project Structure

```
eShop.sln                  # Solution file
Catalog.API/              # Catalog microservice with GraphQL API
  ├── Data/               # Database context and data loaders
  ├── Migrations/         # Entity Framework migrations
  ├── Models/             # Domain models (Product, Brand, ProductType)
  ├── Services/           # Business logic services
  └── Types/              # GraphQL types, queries, and resolvers
```

## Technology Stack

- **Framework**: .NET 8.0
- **GraphQL**: Hot Chocolate
- **Database**: Entity Framework Core
- **Data Loading**: DataLoader pattern for efficient data fetching

## Features

- GraphQL API for product catalog
- Support for filtering and sorting
- Efficient data loading with DataLoader pattern
- Custom GraphQL types and operations

## Getting Started

**Setup instructions will be added soon**

## Development Status

This project is actively being developed. Features and APIs may change without notice.

## Contributing

Contribution guidelines will be added once the project reaches a stable state.

## License

TBD
