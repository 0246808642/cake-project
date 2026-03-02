using AutoMapper;
using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Enums;
using LojaBolo.Domain.Exceptions;
using LojaBolo.Domain.Interfaces;
using LojaBolo.Domain.ValueObjects;

namespace LojaBolo.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var orders = await _uow.Orders.GetAllWithItemsAsync(ct);
        return _mapper.Map<IEnumerable<OrderResponse>>(orders);
    }

    public async Task<IEnumerable<OrderResponse>> GetByCustomerAsync(string customerId, CancellationToken ct = default)
    {
        var orders = await _uow.Orders.GetByCustomerAsync(customerId, ct);
        return _mapper.Map<IEnumerable<OrderResponse>>(orders);
    }

    public async Task<OrderResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Order), id);
        return _mapper.Map<OrderResponse>(order);
    }

    public async Task<OrderResponse> CreateAsync(string customerId, CreateOrderRequest request, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByUserIdAsync(customerId, ct)
            ?? throw new NotFoundException(nameof(Customer), customerId);

        var order = new Order(customerId, request.Notes);

        // Set shipping address if provided, otherwise use customer's address
        if (!string.IsNullOrWhiteSpace(request.ShippingStreet))
        {
            var addr = new Address(
                request.ShippingStreet!, request.ShippingNumber!, request.ShippingComplement ?? "",
                request.ShippingNeighborhood!, request.ShippingCity!, request.ShippingState!, request.ShippingZipCode!);
            order.SetShippingAddress(addr);
        }
        else if (customer.Street is not null)
        {
            var addr = new Address(customer.Street!, customer.Number!, customer.Complement ?? "",
                customer.Neighborhood!, customer.City!, customer.State!, customer.ZipCode!);
            order.SetShippingAddress(addr);
        }

        foreach (var item in request.Items)
        {
            var product = await _uow.Products.GetByIdAsync(item.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), item.ProductId);
            order.AddItem(product, item.Quantity);
            _uow.Products.Update(product);
        }

        await _uow.Orders.AddAsync(order, ct);
        await _uow.CommitAsync(ct);

        var saved = await _uow.Orders.GetByIdWithItemsAsync(order.Id, ct) ?? order;
        return _mapper.Map<OrderResponse>(saved);
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid id, UpdateOrderStatusRequest request, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Order), id);

        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            throw new BusinessRuleException($"Invalid order status: '{request.Status}'.");

        switch (newStatus)
        {
            case OrderStatus.Confirmed: order.Confirm(); break;
            case OrderStatus.Preparing: order.StartPreparing(); break;
            case OrderStatus.ReadyForPickup: order.ReadyForPickup(); break;
            case OrderStatus.Delivered: order.MarkDelivered(); break;
            case OrderStatus.Cancelled: order.Cancel(request.CancelReason ?? "Cancelled by admin"); break;
            default: throw new BusinessRuleException($"Cannot transition to status: {request.Status}.");
        }

        _uow.Orders.Update(order);
        await _uow.CommitAsync(ct);
        return _mapper.Map<OrderResponse>(order);
    }

    public async Task CancelAsync(Guid id, string reason, CancellationToken ct = default)
    {
        var order = await _uow.Orders.GetByIdWithItemsAsync(id, ct)
            ?? throw new NotFoundException(nameof(Order), id);
        order.Cancel(reason);
        _uow.Orders.Update(order);
        await _uow.CommitAsync(ct);
    }
}
