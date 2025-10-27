using FluentValidation;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrderById;

public class GetOrderByIdValidator : AbstractValidator<GetOrderByIdQuery> {
  public GetOrderByIdValidator() {
    RuleFor(x => x.OrderId)
      .NotEmpty().WithMessage("OrderId không được để trống");
  }
}
