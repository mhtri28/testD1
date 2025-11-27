using SM.Core.Enums;

namespace SM.Core.Entities;

public class Promotion(
  string promoCode,
  string? description,
  DiscountType discountType,
  decimal discountValue,
  DateTime startDate,
  DateTime endDate,
  decimal minOrderAmount = 0,
  int usageLimit = 0
) : Base {
    public string PromoCode { get; private set; } = promoCode;
    public string? Description { get; private set; } = description;
    public DiscountType DiscountType { get; private set; } = discountType;
    public decimal DiscountValue { get; private set; } = discountValue;
    public DateTime StartDate { get; private set; } = startDate;
    public DateTime EndDate { get; private set; } = endDate;
    public decimal MinOrderAmount { get; private set; } = minOrderAmount;
    public int UsageLimit { get; private set; } = usageLimit;
    public int UsedCount { get; private set; }
    public PromotionStatus Status { get; private set; } = PromotionStatus.Inactive;

    public void UpdatePromotion(
    string promoCode,
    string? description,
    DiscountType discountType,
    decimal discountValue,
    DateTime startDate,
    DateTime endDate,
    decimal minOrderAmount,
    int usageLimit,
    PromotionStatus status
) {
        if (startDate > endDate)
            throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

        if (UsedCount == 0) {
            PromoCode = promoCode;
            Description = description;
            DiscountType = discountType;
            DiscountValue = discountValue;
            StartDate = startDate;
            EndDate = endDate;
            MinOrderAmount = minOrderAmount;
            UsageLimit = usageLimit;
            Status = status;
            return;
        }

        Description = description ?? Description;

        if (endDate < EndDate) {
            if (endDate < StartDate)
                throw new Exception("Ngày kết thúc không được nhỏ hơn ngày bắt đầu hiện tại.");
        }
        else if (endDate > EndDate) {
            EndDate = endDate;
        }

        if (usageLimit > UsageLimit)
            UsageLimit = usageLimit;

        Status = status;
    }

    public void UpdatePromoCode(string promoCode) {
        PromoCode = promoCode;
    }

    public void IncrementUsedCount() {
        UsedCount++;
    }

    public void Activate() {
        Status = PromotionStatus.Active;
    }

    public void Inactivate() {
        Status = PromotionStatus.Inactive;
    }

    public bool IsValid() {
        var now = DateTime.UtcNow;
        return
          now >= StartDate &&
          now <= EndDate &&
          UsedCount < UsageLimit &&
          Status == PromotionStatus.Inactive;
    }

    public bool CanRemove() {
        return UsedCount == 0 && Status == PromotionStatus.Inactive;
    }
}