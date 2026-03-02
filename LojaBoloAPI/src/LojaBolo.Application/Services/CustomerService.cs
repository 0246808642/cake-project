using AutoMapper;
using LojaBolo.Application.DTOs;
using LojaBolo.Application.Interfaces;
using LojaBolo.Domain.Entities;
using LojaBolo.Domain.Exceptions;
using LojaBolo.Domain.Interfaces;

namespace LojaBolo.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CustomerService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CustomerResponse> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(Customer), userId);
        return _mapper.Map<CustomerResponse>(customer);
    }

    public async Task<CustomerResponse> UpdateProfileAsync(string userId, UpdateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(Customer), userId);
        customer.UpdateProfile(request.FullName, request.Phone);
        _uow.Customers.Update(customer);
        await _uow.CommitAsync(ct);
        return _mapper.Map<CustomerResponse>(customer);
    }

    public async Task<CustomerResponse> UpdateAddressAsync(string userId, UpdateCustomerAddressRequest request, CancellationToken ct = default)
    {
        var customer = await _uow.Customers.GetByUserIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(Customer), userId);
        customer.UpdateAddress(request.Street, request.Number, request.Complement ?? "", request.Neighborhood, request.City, request.State, request.ZipCode);
        _uow.Customers.Update(customer);
        await _uow.CommitAsync(ct);
        return _mapper.Map<CustomerResponse>(customer);
    }

    public async Task CreateProfileAsync(string userId, string fullName, string phone, CancellationToken ct = default)
    {
        if (await _uow.Customers.UserIdExistsAsync(userId, ct)) return;
        var customer = new Customer(userId, fullName, phone);
        await _uow.Customers.AddAsync(customer, ct);
        await _uow.CommitAsync(ct);
    }
}
