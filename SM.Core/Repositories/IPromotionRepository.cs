using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IPromotionRepository : IRepository<Promotion> {
  Task<Promotion?> GetByPromoCodeAsync(string promoCode, CancellationToken ct = default);
  Task<Promotion?> GetActiveByPromoCodeAsync(string promoCode, CancellationToken ct = default);
  Task<bool> ExistsByPromoCodeAsync(string promoCode, CancellationToken ct);
  Task<bool> ExistsByPromoCodeExceptIdAsync(string promoCode, Guid id, CancellationToken ct);
}