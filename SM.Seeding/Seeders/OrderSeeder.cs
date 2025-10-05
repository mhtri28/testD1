using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class OrderSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var orderSet = dbContext.Set<Order>();
    var customerSet = dbContext.Set<Customer>();
    var productSet = dbContext.Set<Product>();
    var promotionSet = dbContext.Set<Promotion>();

    var customers = await customerSet.ToListAsync();
    var products = await productSet.ToListAsync();
    var promotions = await promotionSet.ToListAsync();

    var rand = new Random();
    var orders = new List<Order>();

    for (var i = 1; i <= 30; i++) {
      var customer = customers[rand.Next(customers.Count)];
      var userId = rand.Next(2, 4);

      var chosenProducts = products.OrderBy(_ => rand.Next()).Take(rand.Next(2, 6));
      var items = new List<OrderItem>();
      decimal total = 0;

      foreach (var product in chosenProducts) {
        var quantity = rand.Next(1, 4);
        items.Add(new OrderItem(i, product.Id, quantity, product.Price));
        total += product.Price * quantity;
      }

      int? promoId = null;
      decimal discount = 0;

      if (promotions.Any() && rand.NextDouble() < 0.3) {
        var promo = promotions[rand.Next(promotions.Count)];

        if (promo.IsValid() && total >= promo.MinOrderAmount) {
          promoId = promo.Id;

          discount = promo.DiscountType switch {
            DiscountType.Percent => Math.Round(total * (promo.DiscountValue / 100), 2),
            DiscountType.Fixed => promo.DiscountValue,
            _ => 0
          };

          if (discount > total) {
            discount = total;
          }

          promo.IncrementUsedCount();
        }
      }

      var order = new Order(customer.Id, userId, total, items, promoId, discount);
      order.Paid();
      orders.Add(order);
    }

    await orderSet.AddRangeAsync(orders);
    await dbContext.SaveChangesAsync();
  }
}