# Core Utilities Library

A foundational library that provides core utilities, abstractions, and commonly used components for .NET applications.

## Intended Usage

Use this library as a foundation for your .NET applications. It provides essential utilities and abstractions that are commonly needed across different application types, such as time providers, exception handling, string extensions, and more.

## Installation

Add the package to your project:

```bash
dotnet add package Enigmatry.Entry.Core
```

## Paging

Paged queries derive their request from `PagedRequest<TResponse>`. Give every paged request a validator derived from `PagedRequestValidator<TRequest, TResponse>`: it requires a page number of at least 1 and a page size from a fixed list (20, 50 and 100 unless you pass your own).

```csharp
public class GetProductsValidator : PagedRequestValidator<GetProducts.Request, GetProducts.Response.Item>;
```

`Enigmatry.Entry.Core.EntityFramework` also clamps the page number and page size when it executes the query, as a safety net for requests without a validator.

