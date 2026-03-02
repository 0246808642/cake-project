namespace LojaBolo.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty; // snapshot at order time
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public string Currency { get; private set; } = "BRL";
    public decimal SubTotal => UnitPrice * Quantity;

    public Order? Order { get; private set; }
    public Product? Product { get; private set; }

    protected OrderItem() { }

    public OrderItem(Guid orderId, Guid productId, string productName, int quantity, decimal unitPrice, string currency)
    {
        OrderId = orderId;
        ProductId = productId;
        ProductName = productName;
        SetQuantity(quantity);
        UnitPrice = unitPrice;
        Currency = currency;
    }

    internal void AddQuantity(int quantity)
    {
        SetQuantity(Quantity + quantity);
        SetUpdatedAt();
    }

    private void SetQuantity(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        Quantity = quantity;
    }
}
