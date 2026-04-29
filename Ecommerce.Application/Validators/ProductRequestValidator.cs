using Ecommerce.Application.DTOs.Product;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class ProductRequestValidator : AbstractValidator<ProductRequestDto>
{
    public ProductRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
    }
}