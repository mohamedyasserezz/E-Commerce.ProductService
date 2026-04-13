using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProductMicroService.BLL.DTO;
using ProductMicroService.BLL.ServiceContracts;

namespace ProductMicroService.Api.MinimalApis;

public static class ProductApiEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder builder)
    {
        // GET

        builder.MapGet("/api/products", async (IProductService productService) =>
            {
                var products = await productService.GetAllProductsAsync();
                return Results.Ok(products);
            });


        // Get /api/products/search/productId
        builder.MapGet("/api/products/search/product-id/{productId:guid}", async (IProductService productService, Guid productId) =>
        {
            var product = await productService.GetProductConditionAsync(p => p.ProductId == productId);
            if (product is null)
            {
                return Results.NotFound();
            }
            return Results.Ok(product);


        });


        // Get /api/products/search?name=abc&category=xyz
        builder.MapGet("/api/products/search/{searchvalue}", async (IProductService productService, string searchvalue) =>
        {
            var normalizedSearchValue = searchvalue.Trim().ToLower();

            var products = await productService.GetProductsByConditionAsync(p =>
                p.ProductName.ToLower().Contains(normalizedSearchValue) ||
                p.Category.ToLower().Contains(normalizedSearchValue));


            return Results.Ok(products);
        });


        // POST

        builder.MapPost("/api/products", async (IProductService productService,
                                                        IValidator<ProductAddRequest> validator,
                                                        ProductAddRequest request) =>
        { 

            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var addedProduct = await productService.AddProductAsync(request);
            if (addedProduct is null)
            {
                return Results.Problem("Failed to add product.");
            }
            return Results.Created($"/api/products/search/{addedProduct.ProductId}", addedProduct);
        });


        // PUT


        builder.MapPut("/api/products", async (IProductService productService,
                                                        IValidator<ProductUpdateRequest> validator,
                                                        ProductUpdateRequest request) =>
        {

            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var updatedProduct = await productService.UpdateProductAsync(request);
            if (updatedProduct is null)
            {
                return Results.Problem("Failed to update product.");
            }
            return Results.Ok(updatedProduct);
        });


        // DELETE
        
        builder.MapDelete("/api/products/{productId:guid}", async (IProductService productService, Guid productId) =>
        {
            var deleted = await productService.DeleteProductAsync(productId);
            if (!deleted)
            {
                return Results.Problem("Failed to delete product.");
            }

            return Results.Ok();
        });

        return builder;
    }
}
