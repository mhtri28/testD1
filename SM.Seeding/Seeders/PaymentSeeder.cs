using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class PaymentSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var paymentSet = dbContext.Set<Payment>();
    var orderSet = dbContext.Set<Order>();
    var orders = await orderSet.ToListAsync();
    var rand = new Random();

    var methods = new[] { PaymentMethod.Cash, PaymentMethod.Card, PaymentMethod.EWallet };
    var payments = new List<Payment>();

    foreach (var order in orders) {
      var amount = order.TotalAmount - order.DiscountAmount;
      var method = methods[rand.Next(methods.Length)];

      var payment = new Payment(order.Id, amount, method);
      payment.MarkSuccess();
      payments.Add(payment);
    }

    await paymentSet.AddRangeAsync(payments);
    await dbContext.SaveChangesAsync();
  }
}