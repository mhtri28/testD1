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
    var userSet = dbContext.Set<User>();
    var productSet = dbContext.Set<Product>();
    var promotionSet = dbContext.Set<Promotion>();

    var customers = await customerSet.ToListAsync();
    var users = await userSet.ToListAsync();
    var products = await productSet.ToListAsync();
    var promotions = await promotionSet.ToListAsync();

    var rand = new Random();
    var orders = new List<Order>();

    for (var i = 1; i <= 30; i++) {
      var customer = customers[rand.Next(customers.Count)];
      var user = users[rand.Next(users.Count)];
      var order = new Order(customer.Id, user.Id);

      var chosenProducts = products.OrderBy(_ => rand.Next()).Take(rand.Next(2, 6));
      var items = new List<OrderItem>();
      foreach (var product in chosenProducts) {
        var orderItem = new OrderItem(order.Id, product.Id, rand.Next(1, 5), product.Price);
        items.Add(orderItem);
      }

      order.SetItems(items);

      var promotion = promotions[rand.Next(promotions.Count)];

      var discountAmount = 0m;
      if (promotion.DiscountType == DiscountType.Fixed) {
        discountAmount = decimal.Min(discountAmount, order.TotalPrice);
      } else {
        discountAmount = promotion.DiscountValue / 100 * order.TotalPrice;
      }

      if (promotion.UsedCount < promotion.UsageLimit) {
        order.ApplyPromotion(promotion.Id, discountAmount);
        promotion.IncrementUsedCount();
      }

      orders.Add(order);
    }

    await orderSet.AddRangeAsync(orders);
    await dbContext.SaveChangesAsync();
  }
}