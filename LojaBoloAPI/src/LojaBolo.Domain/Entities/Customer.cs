namespace LojaBolo.Domain.Entities;

public class Customer : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string? Street { get; private set; }
    public string? Number { get; private set; }
    public string? Complement { get; private set; }
    public string? Neighborhood { get; private set; }
    public string? City { get; private set; }
    public string? State { get; private set; }
    public string? ZipCode { get; private set; }

    private readonly List<Order> _orders = new();
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    protected Customer() { }

    public Customer(string userId, string fullName, string phone)
    {
        SetUserId(userId);
        SetFullName(fullName);
        Phone = phone ?? string.Empty;
    }

    public void UpdateProfile(string fullName, string phone)
    {
        SetFullName(fullName);
        Phone = phone ?? string.Empty;
        SetUpdatedAt();
    }

    public void UpdateAddress(string street, string number, string complement, string neighborhood, string city, string state, string zipCode)
    {
        Street = street;
        Number = number;
        Complement = complement;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode;
        SetUpdatedAt();
    }

    private void SetUserId(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("UserId is required.", nameof(userId));
        UserId = userId;
    }

    private void SetFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required.", nameof(fullName));
        FullName = fullName.Trim();
    }
}
