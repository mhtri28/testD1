using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IPromotionRepository : IRepository<Promotion> {
  Task<Promotion?> GetByPromoCodeAsync(string promoCode);
}