namespace LojaBolo.Application.DTOs;

// ---- Category DTOs ----
public record CategoryRequest(string Name, string Description);

public record CategoryResponse(
    Guid Id,
    string Name,
    string Description,
    bool IsActive,
    DateTime CreatedAt
);

// ---- Product DTOs ----
public record ProductRequest(
    string Name,
    string Description,
    decimal Price,
    Guid CategoryId,
    int StockQuantity,
    string? ImageUrl
);

public record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    Guid CategoryId,
    string CategoryName,
    int StockQuantity,
    string? ImageUrl,
    bool IsActive,
    DateTime CreatedAt
);

// ---- Order DTOs ----
public record OrderItemRequest(Guid ProductId, int Quantity);

public record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal SubTotal
);

public record CreateOrderRequest(
    List<OrderItemRequest> Items,
    string? Notes,
    string? ShippingStreet,
    string? ShippingNumber,
    string? ShippingComplement,
    string? ShippingNeighborhood,
    string? ShippingCity,
    string? ShippingState,
    string? ShippingZipCode
);

public record UpdateOrderStatusRequest(string Status, string? CancelReason);

public record OrderResponse(
    Guid Id,
    string CustomerId,
    string CustomerName,
    string Status,
    decimal TotalAmount,
    string Currency,
    string? Notes,
    string? ShippingStreet,
    string? ShippingNumber,
    string? ShippingCity,
    string? ShippingState,
    string? ShippingZipCode,
    List<OrderItemResponse> Items,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// ---- Customer DTOs ----
public record UpdateCustomerRequest(
    string FullName,
    string Phone
);

public record UpdateCustomerAddressRequest(
    string Street,
    string Number,
    string? Complement,
    string Neighborhood,
    string City,
    string State,
    string ZipCode
);

public record CustomerResponse(
    Guid Id,
    string UserId,
    string FullName,
    string Phone,
    string? Street,
    string? Number,
    string? Complement,
    string? Neighborhood,
    string? City,
    string? State,
    string? ZipCode,
    DateTime CreatedAt
);

// ---- Auth DTOs ----
public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    string Phone
);

public record LoginRequest(string Email, string Password);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    string UserId,
    string Email,
    string FullName,
    IList<string> Roles
);

public record RefreshTokenRequest(string AccessToken, string RefreshToken);

// ---- API Responses ----
public record ApiResponse<T>(bool Success, string? Message, T? Data);
public record PagedResponse<T>(bool Success, string? Message, IEnumerable<T> Data, int TotalCount, int Page, int PageSize);
