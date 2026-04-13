namespace ProductMicroService.BLL.DTO;

public record ProductAddRequest(
     string ProductName,
     CategoryOptions Category,
     int QuantityInStock,
     double UnitPrice
    )
{
    public ProductAddRequest() : this(default!, default!, default, default)
    {
        
    }
}
