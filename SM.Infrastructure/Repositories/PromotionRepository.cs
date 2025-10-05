using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class PromotionRepository(AppDbContext db) : EfRepository<Promotion>(db), IPromotionRepository {
  public async Task<Promotion?> GetByPromoCodeAsync(string promoCode) {
    return await Set.FirstOrDefaultAsync(x => x.PromoCode == promoCode);
  }
}