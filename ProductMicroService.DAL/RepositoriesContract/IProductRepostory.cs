using ProductMicroService.DAL.Entities;
using System.Linq.Expressions;

namespace ProductMicroService.DAL.RepositoriesContract;


/// <summary>
/// Represents the contract for a repository that manages product data, providing asynchronous methods for CRUD operations and querying products based on specific conditions.
/// </summary>
public interface IProductRepostory
{
    /// <summary>
    /// Asynchronously retrieves all products from the data source.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of all products. The
    /// collection will be empty if no products are found.</returns>
    Task<IEnumerable<Product>> GetAllProductsAsync();

    /// <summary>
    /// Asynchronously retrieves the first product that matches the specified condition.
    /// </summary>
    /// <param name="condition">An expression that defines the criteria used to filter products. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the first matching product if found;
    /// otherwise, null.</returns>
    Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Asynchronously retrieves a collection of products that satisfy the specified condition.
    /// </summary>
    /// <param name="condition">An expression that defines the filter criteria to select products. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an enumerable collection of products
    /// that match the specified condition. The collection is empty if no products match.</returns>
    Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition);

    /// <summary>
    /// Asynchronously adds a new product to the data store.
    /// </summary>
    /// <param name="product">The product to add. May be null if no product is provided.</param>
    /// <returns>A task that represents the asynchronous add operation. The task result contains the added product if the add
    /// operation succeeds; otherwise, null.</returns>
    Task<Product?> AddProductAsync(Product? product);

    /// <summary>
    /// Updates the specified product in the data store asynchronously.
    /// </summary>
    /// <param name="product">The product to update. If null, the method performs no operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the updated product if the update
    /// succeeds; otherwise, null.</returns>
    Task<Product?> UpdateProductAsync(Product? product);

    /// <summary>
    /// Asynchronously deletes the product with the specified identifier.
    /// </summary>
    /// <param name="productId">The unique identifier of the product to delete.</param>
    /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the product was
    /// successfully deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeleteProductAsync(Guid productId);
}
