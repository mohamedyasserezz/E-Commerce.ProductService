using AutoMapper;
using FluentValidation;
using ProductMicroService.BLL.DTO;
using ProductMicroService.BLL.ServiceContracts;
using ProductMicroService.DAL.Entities;
using ProductMicroService.DAL.RepositoriesContract;
using System.Linq.Expressions;

namespace ProductMicroService.BLL.Services;

internal class ProductService(IValidator<ProductAddRequest> addValidator,
                              IValidator<ProductUpdateRequest> updateValidator,
                              IMapper mapper, IProductRepostory productRepostory) : IProductService
{
    private readonly IValidator<ProductAddRequest> _addValidator = addValidator;
    private readonly IValidator<ProductUpdateRequest> _updateValidator = updateValidator;
    private readonly IMapper _mapper = mapper;
    private readonly IProductRepostory _productRepostory = productRepostory;

    public async Task<ProductResponse?> AddProductAsync(ProductAddRequest request)
    {
        if(request is null)
            throw new ArgumentNullException(nameof(request));

        var validationResult = await _addValidator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            string errors = string.Join(" ,", validationResult.Errors.Select(e => e.ErrorMessage));

            throw new ArgumentException($"Validation failed: {errors}");
        }

        var productEntity = _mapper.Map<Product>(request);

        var addedProduct = await _productRepostory.AddProductAsync(productEntity);

        if (addedProduct is null)
            return null;

        var productResponse = _mapper.Map<ProductResponse>(addedProduct);

        return productResponse;
    }

    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        var existingProduct = await _productRepostory.GetProductByConditionAsync(p => p.ProductId == productId);

        if (existingProduct is null)
            return false;


        var deleteResult = await _productRepostory.DeleteProductAsync(productId);

        return deleteResult;
    }

    public async Task<List<ProductResponse>> GetAllProductsAsync()
    {
        var products = await _productRepostory.GetAllProductsAsync(); 

        var productResponses = _mapper.Map<List<ProductResponse>>(products);

        return productResponses;
    }

    public async Task<ProductResponse?> GetProductConditionAsync(Expression<Func<Product, bool>> condition)
    {
        var product = await _productRepostory.GetProductByConditionAsync(condition);

        if (product is null)
            return null;

        var productResponse = _mapper.Map<ProductResponse>(product);

        return productResponse;
    }

    public async Task<List<ProductResponse?>> GetProductsByConditionAsync(Expression<Func<Product, bool>> condition)
    {
        var products = await _productRepostory.GetProductsByConditionAsync(condition);

        if (products is null || !products.Any())
            return new List<ProductResponse?>();

        var productResponses = _mapper.Map<List<ProductResponse?>>(products);

        return productResponses;
    }

    public async Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));

        var existingProduct = await _productRepostory.GetProductByConditionAsync(p => p.ProductId == request.ProductId);

        if (existingProduct is null)
            return null;

        var validationResult = _updateValidator.Validate(request);

        if (!validationResult.IsValid)
        {
            string errors = string.Join(" ,", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ArgumentException($"Validation failed: {errors}");
        }

        var updatedProductEntity = _mapper.Map<Product>(request);
        var updatedProduct = await _productRepostory.UpdateProductAsync(updatedProductEntity);

        if(updatedProduct is null)
            return null;

        var productResponse = _mapper.Map<ProductResponse>(updatedProduct);

        return productResponse;
    }
}
