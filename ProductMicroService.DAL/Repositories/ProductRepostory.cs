using Microsoft.EntityFrameworkCore;
using ProductMicroService.DAL.Data;
using ProductMicroService.DAL.Entities;
using ProductMicroService.DAL.RepositoriesContract;
using System.Linq.Expressions;

namespace ProductMicroService.DAL.Repositories;

internal class ProductRepostory : IProductRepostory
{
    private readonly ApplicationDbContext _dbContext;

    public ProductRepostory(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Product?> AddProductAsync(Product? product)
    {
        if (product is null) return null;

         _dbContext.Products.Add(product);

        await _dbContext.SaveChangesAsync();

        return product; 
    }

    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        Product? exisitingProduct = _dbContext.Products.FirstOrDefault(p => p.ProductId == productId);

        if (exisitingProduct != null)
        {
            _dbContext.Products.Remove(exisitingProduct);

            int numberOfRowsAffected = await _dbContext.SaveChangesAsync();

            return numberOfRowsAffected > 0;
        }

        return false;

    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    => await _dbContext.Products.ToListAsync();

    

    public async Task<Product?> GetProductByConditionAsync(Expression<Func<Product, bool>> condition)
    => await _dbContext.Products.FirstOrDefaultAsync(condition);
    

    public async Task<IEnumerable<Product?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition)
    => await _dbContext.Products.Where(condition).ToListAsync();

    

    public async Task<Product?> UpdateProductAsync(Product? product)
    {
        var exisitingProduct = await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (exisitingProduct is null) 
            return null;

        exisitingProduct.ProductName = product.ProductName;

        exisitingProduct.Category = product.Category;

        exisitingProduct.QuantityInStock = product.QuantityInStock;

        exisitingProduct.UnitPrice = product.UnitPrice;


        await _dbContext.SaveChangesAsync();

        return exisitingProduct;

    }
}
