namespace LojaBolo.Domain.ValueObjects;

public sealed class Address : IEquatable<Address>
{
    public string Street { get; }
    public string Number { get; }
    public string Complement { get; }
    public string Neighborhood { get; }
    public string City { get; }
    public string State { get; }
    public string ZipCode { get; }

    public Address(string street, string number, string complement, string neighborhood, string city, string state, string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street)) throw new ArgumentException("Street is required.", nameof(street));
        if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("City is required.", nameof(city));
        if (string.IsNullOrWhiteSpace(state)) throw new ArgumentException("State is required.", nameof(state));
        if (string.IsNullOrWhiteSpace(zipCode)) throw new ArgumentException("ZipCode is required.", nameof(zipCode));

        Street = street;
        Number = number;
        Complement = complement ?? string.Empty;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode.Replace("-", "").Trim();
    }

    public bool Equals(Address? other) =>
        other is not null &&
        Street == other.Street && Number == other.Number &&
        City == other.City && State == other.State && ZipCode == other.ZipCode;

    public override bool Equals(object? obj) => Equals(obj as Address);
    public override int GetHashCode() => HashCode.Combine(Street, Number, City, State, ZipCode);
    public override string ToString() => $"{Street}, {Number} - {City}/{State} - {ZipCode}";
}
