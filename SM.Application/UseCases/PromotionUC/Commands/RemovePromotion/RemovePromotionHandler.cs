using MediatR;
using SM.Application.Exceptions;
using SM.Core.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Commands.RemovePromotion;

public class RemovePromotionHandler(IPromotionRepository promotionRepository) : IRequestHandler<RemovePromotionCommand, Unit> {
    public async Task<Unit> Handle(RemovePromotionCommand cmd, CancellationToken ct) {
        var promotion = await promotionRepository.GetByIdAsync(cmd.Id, ct);
        if (promotion == null) {
            throw new NotFoundException("Không tìm thấy khuyến mãi");
        }

        if (!promotion.CanRemove()) {
            throw new InvalidOperationException("Không thể xóa khuyến mãi khi đang hoạt động hoặc đã được sử dụng.");
        }

        await promotionRepository.DeleteAsync(promotion, ct);
        return Unit.Value;
    }
}
