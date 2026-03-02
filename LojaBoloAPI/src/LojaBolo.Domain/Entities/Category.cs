using LojaBolo.Domain.Entities;
using LojaBolo.Domain.ValueObjects;

namespace LojaBolo.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    private readonly List<Product> _products = new();
    public IReadOnlyCollection<Product> Products => _products.AsReadOnly();

    protected Category() { }

    public Category(string name, string description)
    {
        SetName(name);
        Description = description ?? string.Empty;
    }

    public void Update(string name, string description)
    {
        SetName(name);
        Description = description ?? string.Empty;
        SetUpdatedAt();
    }

    public void Deactivate() { IsActive = false; SetUpdatedAt(); }
    public void Activate() { IsActive = true; SetUpdatedAt(); }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.", nameof(name));
        Name = name.Trim();
    }
}
