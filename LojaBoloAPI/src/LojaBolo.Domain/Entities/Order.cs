using LojaBolo.Domain.Enums;
using LojaBolo.Domain.ValueObjects;

namespace LojaBolo.Domain.Entities;

public class Order : BaseEntity
{
    public string CustomerId { get; private set; } = string.Empty;
    public Customer? Customer { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public string? Notes { get; private set; }

    // Shipping Address (stored flat for historical snapshot)
    public string? ShippingStreet { get; private set; }
    public string? ShippingNumber { get; private set; }
    public string? ShippingComplement { get; private set; }
    public string? ShippingNeighborhood { get; private set; }
    public string? ShippingCity { get; private set; }
    public string? ShippingState { get; private set; }
    public string? ShippingZipCode { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public decimal TotalAmount => _items.Sum(i => i.SubTotal);
    public string Currency { get; private set; } = "BRL";

    protected Order() { }

    public Order(string customerId, string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(customerId)) throw new ArgumentException("CustomerId is required.", nameof(customerId));
        CustomerId = customerId;
        Notes = notes;
    }

    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        EnsureCanBeModified();

        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem is not null)
        {
            existingItem.AddQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(Id, product.Id, product.Name, quantity, product.Price, product.Currency));
        }

        product.RemoveStock(quantity);
        SetUpdatedAt();
    }

    public void RemoveItem(Guid productId)
    {
        EnsureCanBeModified();
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new InvalidOperationException("Item not found in order.");
        _items.Remove(item);
        SetUpdatedAt();
    }

    public void SetShippingAddress(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);
        EnsureCanBeModified();
        ShippingStreet = address.Street;
        ShippingNumber = address.Number;
        ShippingComplement = address.Complement;
        ShippingNeighborhood = address.Neighborhood;
        ShippingCity = address.City;
        ShippingState = address.State;
        ShippingZipCode = address.ZipCode;
        SetUpdatedAt();
    }

    public void Confirm()
    {
        if (_items.Count == 0) throw new InvalidOperationException("Cannot confirm an empty order.");
        EnsureStatus(OrderStatus.Pending, "confirm");
        Status = OrderStatus.Confirmed;
        SetUpdatedAt();
    }

    public void StartPreparing()
    {
        EnsureStatus(OrderStatus.Confirmed, "start preparing");
        Status = OrderStatus.Preparing;
        SetUpdatedAt();
    }

    public void ReadyForPickup()
    {
        EnsureStatus(OrderStatus.Preparing, "mark as ready");
        Status = OrderStatus.ReadyForPickup;
        SetUpdatedAt();
    }

    public void MarkDelivered()
    {
        if (Status is not (OrderStatus.ReadyForPickup or OrderStatus.OutForDelivery))
            throw new InvalidOperationException("Order must be ready or out for delivery to be marked as delivered.");
        Status = OrderStatus.Delivered;
        SetUpdatedAt();
    }

    public void Cancel(string reason)
    {
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot cancel a delivered or already cancelled order.");
        Status = OrderStatus.Cancelled;
        Notes = string.IsNullOrWhiteSpace(Notes) ? $"Cancelled: {reason}" : $"{Notes} | Cancelled: {reason}";
        SetUpdatedAt();
    }

    private void EnsureCanBeModified()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Order can only be modified when in Pending status.");
    }

    private void EnsureStatus(OrderStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidOperationException($"Cannot {action} order. Current status: {Status}. Expected: {expected}.");
    }
}
