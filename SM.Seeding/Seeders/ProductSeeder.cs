using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class ProductSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var productSet = dbContext.Set<Product>();

    var data = new (int CategoryId, int SupplierId, string Name, string Barcode, decimal Price, string Unit, string UrlImage, int Quantity)[] {
        (2, 1, "Coca Cola lon", "8900000000001", 314838, "hộp", "/products/01_CocaColalon.jpg", 150),
        (1, 3, "Pepsi lon", "8900000000002", 114807, "cái", "/products/02_Pepsilon.jpg", 200),
        (3, 3, "Trà Xanh 0 độ", "8900000000003", 415725, "tuýp", "/products/03_TraXanh0do.jpg", 80),
        (2, 1, "Sting dâu", "8900000000004", 351670, "cái", "/products/04_Stingdau.jpg", 120),
        (3, 2, "Red Bull", "8900000000005", 402179, "lon", "/products/05_RedBull.jpg", 95),
        (2, 2, "Bánh Oreo", "8900000000006", 209283, "chai", "/products/06_BanhOreo.jpg", 175),
        (5, 3, "Bánh Chocopie", "8900000000007", 212528, "lon", "/products/07_BanhChocopie.jpg", 130),
        (1, 2, "Kẹo Alpenliebe", "8900000000008", 34313, "lon", "/products/08_KeoAlpenliebe.jpg", 250),
        (5, 1, "Kẹo bạc hà", "8900000000009", 316289, "cái", "/products/09_Keobacha.jpg", 300),
        (1, 2, "Socola KitKat", "8900000000010", 139959, "chai", "/products/10_SocolaKitKat.jpg", 85),
        (5, 1, "Nước mắm Nam Ngư", "8900000000011", 51792, "chai", "/products/11_NuocmamNamNgu.jpg", 60),
        (2, 2, "Nước tương Maggi", "8900000000012", 462539, "lon", "/products/12_NuoctuongMaggi.jpg", 45),
        (5, 3, "Muối i-ốt", "8900000000013", 173302, "cái", "/products/13_Muoii-ot.jpg", 400),
        (1, 1, "Bột ngọt Ajinomoto", "8900000000014", 443069, "cái", "/products/14_BotngotAjinomoto.jpg", 180),
        (2, 2, "Dầu ăn Tường An", "8900000000015", 281354, "tuýp", "/products/15_DauanTuongAn.jpg", 90),
        (2, 1, "Nồi cơm điện", "8900000000016", 405347, "hộp", "/products/16_Noicomdien.jpg", 25),
        (1, 3, "Ấm siêu tốc", "8900000000017", 113087, "chai", "/products/17_Amsieutoc.jpg", 40),
        (3, 2, "Quạt máy", "8900000000018", 69968, "hộp", "/products/18_Quatmay.jpg", 30),
        (4, 1, "Bếp gas mini", "8900000000019", 416845, "lon", "/products/19_Bepgasmini.jpg", 15),
        (3, 3, "Máy xay sinh tố", "8900000000020", 334564, "hộp", "/products/20_Mayxaysinhto.jpg", 35),
        (1, 1, "Sữa rửa mặt Hazeline", "8900000000021", 188475, "lon", "/products/21_SuaruamatHazeline.jpg", 110),
        (4, 1, "Kem dưỡng da Pond's", "8900000000022", 413840, "hộp", "/products/22_KemduongdaPond's.jpg", 75),
        (3, 3, "Dầu gội Sunsilk", "8900000000023", 158950, "tuýp", "/products/23_DaugoiSunsilk.jpg", 140),
        (4, 2, "Sữa tắm Dove", "8900000000024", 336928, "chai", "/products/24_SuatamDove.jpg", 160),
        (1, 1, "Nước hoa Romano", "8900000000025", 352508, "cái", "/products/25_NuochoaRomano.jpg", 55),
        (1, 1, "Cà phê G7", "8900000000026", 201228, "lon", "/products/26_CapheG7.jpg", 220),
        (2, 1, "Trà Lipton", "8900000000027", 38039, "cái", "/products/27_TraLipton.jpg", 190),
        (2, 3, "Sữa Vinamilk", "8900000000028", 252845, "chai", "/products/28_SuaVinamilk.jpg", 280),
        (3, 1, "Sữa TH True Milk", "8900000000029", 35278, "hộp", "/products/29_SuaTHTrueMilk.jpg", 240),
        (3, 2, "Nước suối Lavie", "8900000000030", 331637, "lon", "/products/30_NuocsuoiLavie.jpg", 500),
        (5, 3, "Khăn giấy Tempo", "8900000000031", 102525, "chai", "/products/31_KhangiayTempo.jpg", 320),
        (4, 3, "Giấy vệ sinh Pulppy", "8900000000032", 495429, "chai", "/products/32_GiayvesinhPulppy.jpg", 270),
        (3, 2, "Bình nước Lock&Lock", "8900000000033", 354771, "gói", "/products/33_BinhnuocLock&Lock.jpg", 65),
        (2, 1, "Hộp nhựa Tupperware", "8900000000034", 297415, "cái", "/products/34_HopnhuaTupperware.jpg", 50),
        (1, 3, "Dao Inox", "8900000000035", 47523, "hộp", "/products/35_DaoInox.jpg", 100),
        (3, 1, "Bàn chải Colgate", "8900000000036", 136417, "chai", "/products/36_BanchaiColgate.jpg", 210),
        (2, 2, "Kem đánh răng P/S", "8900000000037", 93713, "hộp", "/products/37_KemdanhrangPS.jpg", 185),
        (2, 3, "Nước súc miệng Listerine", "8900000000038", 223906, "gói", "/products/38_NuocsucmiengListerine.jpg", 95),
        (1, 2, "Bông tẩy trang", "8900000000039", 317819, "tuýp", "/products/39_Bongtaytrang.jpg", 155),
        (4, 1, "Khẩu trang 3M", "8900000000040", 464252, "gói", "/products/40_Khautrang3M.jpg", 450),
        (3, 1, "Bánh mì sandwich", "8900000000041", 279350, "cái", "/products/41_Banhmisandwich.jpg", 70),
        (5, 2, "Mì gói Hảo Hảo", "8900000000042", 9413, "hộp", "/products/42_MigoiHaoHao.jpg", 600),
        (1, 2, "Mì Omachi", "8900000000043", 26616, "hộp", "/products/43_MiOmachi.jpg", 480),
        (5, 2, "Bún khô", "8900000000044", 350911, "gói", "/products/44_Bunkho.jpg", 200),
        (3, 1, "Phở ăn liền", "8900000000045", 407779, "tuýp", "/products/45_Phoanlien.jpg", 350),
        (1, 1, "Nước ngọt Sprite", "8900000000046", 230083, "hộp", "/products/46_NuocngotSprite.jpg", 170),
        (1, 3, "Trà sữa đóng chai", "8900000000047", 15130, "cái", "/products/47_Trasuadongchai.jpg", 135),
        (3, 3, "Snack Oishi", "8900000000048", 43415, "cái", "/products/48_SnackOishi.jpg", 290),
        (4, 2, "Snack Lay's", "8900000000049", 83536, "tuýp", "/products/49_SnackLay's.jpg", 310),
        (1, 2, "Kẹo dẻo Haribo", "8900000000050", 328680, "cái", "/products/50_KeodeoHaribo.jpg", 225)
    };

    var products = data.Select(p =>
      new Product(
        Utils.IntStringToGuid(p.CategoryId.ToString()),
        Utils.IntStringToGuid(p.SupplierId.ToString()),
        p.UrlImage,
        p.Name, p.Price, p.Unit, p.Barcode, p.Quantity
      )
    ).ToList();

    await productSet.AddRangeAsync(products);
    await dbContext.SaveChangesAsync();
  }
}