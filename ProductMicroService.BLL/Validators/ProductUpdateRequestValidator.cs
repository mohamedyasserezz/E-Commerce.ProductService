using FluentValidation;
using ProductMicroService.BLL.DTO;

namespace ProductMicroService.BLL.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {

        RuleFor(x => x.ProductId).NotEmpty()
            .WithMessage("Product ID is required.");

        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product name is required.");


        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .IsInEnum().WithMessage("Invalid category. Valid categories are: Electronics, HomeAppliances, Furniture, Accessories.");

        RuleFor(x => x.QuantityInStock)
            .GreaterThanOrEqualTo(0).WithMessage("Quantity in stock must be greater than or equal to 0.");


        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0.");
    }
}
