using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class ProductSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var productSet = dbContext.Set<Product>();

    var data = new (int CategoryId, int SupplierId, string Name, string Barcode, decimal Price, string Unit)[] {
      (2, 1, "Coca Cola lon", "8900000000001", 314838, "hộp"),
      (1, 3, "Pepsi lon", "8900000000002", 114807, "cái"),
      (3, 3, "Trà Xanh 0 độ", "8900000000003", 415725, "tuýp"),
      (2, 1, "Sting dâu", "8900000000004", 351670, "cái"),
      (3, 2, "Red Bull", "8900000000005", 402179, "lon"),
      (2, 2, "Bánh Oreo", "8900000000006", 209283, "chai"),
      (5, 3, "Bánh Chocopie", "8900000000007", 212528, "lon"),
      (1, 2, "Kẹo Alpenliebe", "8900000000008", 34313, "lon"),
      (5, 1, "Kẹo bạc hà", "8900000000009", 316289, "cái"),
      (1, 2, "Socola KitKat", "8900000000010", 139959, "chai"),
      (5, 1, "Nước mắm Nam Ngư", "8900000000011", 51792, "chai"),
      (2, 2, "Nước tương Maggi", "8900000000012", 462539, "lon"),
      (5, 3, "Muối i-ốt", "8900000000013", 173302, "cái"),
      (1, 1, "Bột ngọt Ajinomoto", "8900000000014", 443069, "cái"),
      (2, 2, "Dầu ăn Tường An", "8900000000015", 281354, "tuýp"),
      (2, 1, "Nồi cơm điện", "8900000000016", 405347, "hộp"),
      (1, 3, "Ấm siêu tốc", "8900000000017", 113087, "chai"),
      (3, 2, "Quạt máy", "8900000000018", 69968, "hộp"),
      (4, 1, "Bếp gas mini", "8900000000019", 416845, "lon"),
      (3, 3, "Máy xay sinh tố", "8900000000020", 334564, "hộp"),
      (1, 1, "Sữa rửa mặt Hazeline", "8900000000021", 188475, "lon"),
      (4, 1, "Kem dưỡng da Pond's", "8900000000022", 413840, "hộp"),
      (3, 3, "Dầu gội Sunsilk", "8900000000023", 158950, "tuýp"),
      (4, 2, "Sữa tắm Dove", "8900000000024", 336928, "chai"),
      (1, 1, "Nước hoa Romano", "8900000000025", 352508, "cái"),
      (1, 1, "Cà phê G7", "8900000000026", 201228, "lon"),
      (2, 1, "Trà Lipton", "8900000000027", 38039, "cái"),
      (2, 3, "Sữa Vinamilk", "8900000000028", 252845, "chai"),
      (3, 1, "Sữa TH True Milk", "8900000000029", 35278, "hộp"),
      (3, 2, "Nước suối Lavie", "8900000000030", 331637, "lon"),
      (5, 3, "Khăn giấy Tempo", "8900000000031", 102525, "chai"),
      (4, 3, "Giấy vệ sinh Pulppy", "8900000000032", 495429, "chai"),
      (3, 2, "Bình nước Lock&Lock", "8900000000033", 354771, "gói"),
      (2, 1, "Hộp nhựa Tupperware", "8900000000034", 297415, "cái"),
      (1, 3, "Dao Inox", "8900000000035", 47523, "hộp"),
      (3, 1, "Bàn chải Colgate", "8900000000036", 136417, "chai"),
      (2, 2, "Kem đánh răng P/S", "8900000000037", 93713, "hộp"),
      (2, 3, "Nước súc miệng Listerine", "8900000000038", 223906, "gói"),
      (1, 2, "Bông tẩy trang", "8900000000039", 317819, "tuýp"),
      (4, 1, "Khẩu trang 3M", "8900000000040", 464252, "gói"),
      (3, 1, "Bánh mì sandwich", "8900000000041", 279350, "cái"),
      (5, 2, "Mì gói Hảo Hảo", "8900000000042", 9413, "hộp"),
      (1, 2, "Mì Omachi", "8900000000043", 26616, "hộp"),
      (5, 2, "Bún khô", "8900000000044", 350911, "gói"),
      (3, 1, "Phở ăn liền", "8900000000045", 407779, "tuýp"),
      (1, 1, "Nước ngọt Sprite", "8900000000046", 230083, "hộp"),
      (1, 3, "Trà sữa đóng chai", "8900000000047", 15130, "cái"),
      (3, 3, "Snack Oishi", "8900000000048", 43415, "cái"),
      (4, 2, "Snack Lay's", "8900000000049", 83536, "tuýp"),
      (1, 2, "Kẹo dẻo Haribo", "8900000000050", 328680, "cái")
    };

    var products = data.Select(p =>
      new Product(
        Utils.IntStringToGuid(p.CategoryId.ToString()),
        Utils.IntStringToGuid(p.SupplierId.ToString()),
        "/products/template.jpg",
        p.Name, p.Price, p.Unit, p.Barcode
      )
    ).ToList();

    await productSet.AddRangeAsync(products);
    await dbContext.SaveChangesAsync();
  }
}