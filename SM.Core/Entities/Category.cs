namespace SM.Core.Entities;

public class Category(string categoryName) : Base {
  public string CategoryName { get; private set; } = categoryName;

  public void UpdateCategoryName(string categoryName) {
    CategoryName = categoryName;
  }
}