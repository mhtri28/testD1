using SM.Core.Enums;
using SM.Core.Exceptions;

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
  public PromotionStatus Status { get; private set; } = PromotionStatus.Active;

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
    if (endDate < startDate) {
      throw new PromotionUpdateException("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");
    }

    // ---- CASE 1: Chưa có bất kỳ lượt sử dụng nào -> cho phép chỉnh full ----
    if (UsedCount == 0) {
      if (startDate.Date != StartDate.Date && startDate.Date < DateTime.Now.Date) {
        throw new PromotionUpdateException("Ngày bắt đầu không được nằm trong quá khứ.");
      }

      if (endDate.Date != EndDate.Date && endDate.Date < DateTime.Now.Date) {
        throw new PromotionUpdateException("Ngày kết thúc không được nằm trong quá khứ.");
      }

      PromoCode = promoCode;
      Description = description;
      DiscountType = discountType;
      DiscountValue = discountValue;

      if (startDate != StartDate) {
        StartDate = startDate;
      }

      if (endDate != EndDate) {
        EndDate = endDate;
      }

      MinOrderAmount = minOrderAmount;
      UsageLimit = usageLimit;
      Status = status;
      return;
    }

    // ---- CASE 2: Đã có người sử dụng -> giới hạn cập nhật ----
    if (promoCode != PromoCode) {
      throw new PromotionUpdateException("Không thể thay đổi mã khuyến mãi vì đã có lượt sử dụng.");
    }

    if (discountType != DiscountType) {
      throw new PromotionUpdateException("Không thể thay đổi loại giảm giá vì đã có lượt sử dụng.");
    }

    if (discountValue != DiscountValue) {
      throw new PromotionUpdateException("Không thể thay đổi giá trị giảm giá vì đã có lượt sử dụng.");
    }

    if (startDate != StartDate) {
      throw new PromotionUpdateException("Không thể thay đổi ngày bắt đầu vì đã có lượt sử dụng.");
    }

    if (minOrderAmount != MinOrderAmount) {
      throw new PromotionUpdateException("Không thể thay đổi giá trị đơn hàng tối thiểu vì đã có lượt sử dụng.");
    }

    // ---- Cập nhật các trường được phép ----

    // Cho chỉnh mô tả
    Description = description ?? Description;

    // Cho phép thay đổi EndDate nhưng phải >= StartDate
    if (endDate < StartDate) {
      throw new PromotionUpdateException("Ngày kết thúc không được nhỏ hơn ngày bắt đầu hiện tại.");
    }

    // Nếu đã có người sử dụng thì không cho rút ngắn
    if (endDate < EndDate) {
      throw new PromotionUpdateException("Không thể rút ngắn ngày kết thúc vì mã đã có lượt sử dụng.");
    }

    EndDate = endDate;

    // Cho phép tăng hoặc giảm usageLimit nhưng phải >= UsedCount
    if (usageLimit < UsedCount) {
      throw new PromotionUpdateException($"Giới hạn sử dụng không được nhỏ hơn số lượt đã dùng ({UsedCount}).");
    }

    UsageLimit = usageLimit;

    // Cho chỉnh trạng thái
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
    var now = DateTime.Now;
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