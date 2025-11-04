namespace SM.Core.Entities;

public abstract class Base {
  public Guid Id { get; private set; } = Guid.NewGuid();

  public void SetId(Guid id) {
    Id = id;
  }
}