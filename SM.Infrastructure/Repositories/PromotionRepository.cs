using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class PromotionRepository(AppDbContext db) : EfRepository<Promotion>(db), IPromotionRepository {
  public async Task<Promotion?> GetByPromoCodeAsync(string promoCode, CancellationToken ct = default) {
    return await Set.FirstOrDefaultAsync(x => x.PromoCode == promoCode, ct);
  }

  public async Task<Promotion?> GetActiveByPromoCodeAsync(string promoCode, CancellationToken ct = default) {
    var now = DateTime.UtcNow;
    
    return await Set
      .Where(x => 
        x.PromoCode == promoCode &&
        x.Status == PromotionStatus.Active &&
        x.StartDate <= now &&
        x.EndDate >= now &&
        x.UsedCount < x.UsageLimit
      )
      .OrderBy(x => x.StartDate) // Nếu có nhiều, lấy cái bắt đầu sớm nhất
      .FirstOrDefaultAsync(ct);
  }
}