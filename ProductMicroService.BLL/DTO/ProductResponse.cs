using System;
using System.Collections.Generic;
using System.Text;

namespace ProductMicroService.BLL.DTO;

public record ProductResponse(
     Guid ProductId,
     string ProductName,
     string Category,
     int QuantityInStock,
     double UnitPrice
    )
{
    public ProductResponse() : this(default, default!, default!, default, default)
    {

    }
}
