using ProductMicroService.BLL.DTO;
using ProductMicroService.DAL.Entities;
using System.Linq.Expressions;

namespace ProductMicroService.BLL.ServiceContracts;

public interface IProductService
{
    /// <summary>
    /// Asynchronously retrieves all products.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of product responses. The
    /// list will be empty if no products are found.</returns>
    Task<List<ProductResponse>> GetAllProductsAsync();

    /// <summary>
    /// Asynchronously retrieves a list of products that satisfy the specified condition.
    /// </summary>
    /// <remarks>The condition expression is evaluated against each product in the data source. This method
    /// does not guarantee the order of the returned products.</remarks>
    /// <param name="condition">An expression that defines the filter criteria to select products. The expression is applied to each product to
    /// determine whether it should be included in the result.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a list of products matching the
    /// specified condition. The list will be empty if no products match.</returns>
    Task<List<ProductResponse?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Asynchronously retrieves the first product that matches the specified condition.
    /// </summary>
    /// <param name="condition">An expression that defines the condition to filter products. The expression is applied to each product to
    /// determine if it matches.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="ProductResponse"/> if a
    /// matching product is found; otherwise, <see langword="null"/>.</returns>
    Task<ProductResponse?> GetProductConditionAsync(Expression<Func<Product, bool>> condition);
    /// <summary>
    /// Asynchronously adds a new product using the specified request data.
    /// </summary>
    /// <param name="request">The details of the product to add. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a ProductResponse with information
    /// about the added product, or null if the product could not be added.</returns>
    Task<ProductResponse?> AddProductAsync(ProductAddRequest request);
    /// <summary>
    /// Updates an existing product with the specified values asynchronously.
    /// </summary>
    /// <param name="request">An object containing the updated product information. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a ProductResponse with the updated
    /// product details if the update is successful; otherwise, null.</returns>
    Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request);

    /// <summary>
    /// Asynchronously deletes the product with the specified identifier.
    /// </summary>
    /// <param name="productId">The unique identifier of the product to delete.</param>
    /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the product was
    /// successfully deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeleteProductAsync(Guid productId);
}
