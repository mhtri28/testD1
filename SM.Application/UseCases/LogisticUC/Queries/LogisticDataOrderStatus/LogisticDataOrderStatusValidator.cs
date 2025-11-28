using FluentValidation;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrderStatus
{
    public class LogisticDataOrderStatusValidator
        : AbstractValidator<LogisticDataOrderStatusQueries>
    {
        public LogisticDataOrderStatusValidator()
        {
            RuleFor(x => x.month)
                .NotNull()
                .GreaterThanOrEqualTo(1).WithMessage("Tháng phải từ 1 đến 12")
                .LessThanOrEqualTo(12).WithMessage("Tháng phải từ 1 đến 12");

            RuleFor(x => x.year)
                .NotNull()
                .GreaterThanOrEqualTo(2024).WithMessage("Năm phải lớn hơn hoặc bằng 2024")
                .LessThanOrEqualTo(DateTime.Today.Year + 5).WithMessage("Không được chọn năm quá xa trong tương lai");

        }
    }
}
