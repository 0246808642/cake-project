using LojaBolo.Domain.ValueObjects;

namespace LojaBolo.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public Guid CategoryId { get; private set; }
    public Category? Category { get; private set; }
    public string? ImageUrl { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Money GetPrice() => new Money(Price, Currency);

    protected Product() { }

    public Product(string name, string description, Money price, Guid categoryId, int stockQuantity = 0, string? imageUrl = null)
    {
        SetName(name);
        Description = description ?? string.Empty;
        SetPrice(price);
        SetCategory(categoryId);
        SetStock(stockQuantity);
        ImageUrl = imageUrl;
    }

    public void Update(string name, string description, Money price, Guid categoryId, string? imageUrl)
    {
        SetName(name);
        Description = description ?? string.Empty;
        SetPrice(price);
        SetCategory(categoryId);
        ImageUrl = imageUrl;
        SetUpdatedAt();
    }

    public void UpdateStock(int quantity)
    {
        SetStock(quantity);
        SetUpdatedAt();
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        StockQuantity += quantity;
        SetUpdatedAt();
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        if (StockQuantity < quantity) throw new InvalidOperationException($"Insufficient stock. Available: {StockQuantity}.");
        StockQuantity -= quantity;
        SetUpdatedAt();
    }

    public void Deactivate() { IsActive = false; SetUpdatedAt(); }
    public void Activate() { IsActive = true; SetUpdatedAt(); }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.", nameof(name));
        Name = name.Trim();
    }

    private void SetPrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);
        Price = price.Amount;
        Currency = price.Currency;
    }

    private void SetCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty) throw new ArgumentException("Category ID is required.", nameof(categoryId));
        CategoryId = categoryId;
    }

    private void SetStock(int quantity)
    {
        if (quantity < 0) throw new ArgumentException("Stock quantity cannot be negative.", nameof(quantity));
        StockQuantity = quantity;
    }
}
