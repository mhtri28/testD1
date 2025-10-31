using FluentValidation;

namespace SM.Application.UseCases.OrderUC.Queries.GetCurrentPendingOrders;

public class GetCurrentPendingOrdersValidator : AbstractValidator<GetCurrentPendingOrdersQuery>
{
    public GetCurrentPendingOrdersValidator()
    {
        // No parameters to validate currently; placeholder to ensure pipeline consistency
        RuleFor(_ => 1).Equal(1);
    }
}


