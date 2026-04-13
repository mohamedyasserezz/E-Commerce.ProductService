namespace ProductMicroService.BLL.DTO;

public record ProductUpdateRequest(
     Guid ProductId,
     string ProductName,
     CategoryOptions Category,
     int QuantityInStock,
     double UnitPrice
    )
{
    public ProductUpdateRequest() : this(default, default!, default, default, default)
    {

    }
}
