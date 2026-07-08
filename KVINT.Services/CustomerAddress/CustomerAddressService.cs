using KVINT.Core.DTOs.Address;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.Addresses;

public class CustomerAddressService : ICustomerAddressService
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerAddressService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CustomerAddressDto>> GetByCustomerIdAsync(int customerId)
    {
        var addresses = await _unitOfWork.CustomerAddresses.GetByCustomerIdAsync(customerId);
        return addresses.Select(MapToDto);
    }

    public async Task<CustomerAddressDto?> GetByIdAsync(int id)
    {
        var address = await _unitOfWork.CustomerAddresses.GetByIdAsync(id);
        return address == null ? null : MapToDto(address);
    }

    public async Task<CustomerAddressDto> CreateAsync(int customerId, CreateCustomerAddressDto dto)
    {
        if (dto.IsDefault)
        {
            var existing = await _unitOfWork.CustomerAddresses.GetDefaultAsync(customerId);
            if (existing != null)
            {
                existing.IsDefault = false;
                _unitOfWork.CustomerAddresses.Update(existing);
            }
        }

        var address = new Core.Entities.CustomerAddress
        {
            CustomerId = customerId,
            Type = dto.Type,
            RecipientName = dto.RecipientName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Country = dto.Country,
            City = dto.City,
            Street = dto.Street,
            Building = dto.Building,
            Apartment = dto.Apartment,
            PostalCode = dto.PostalCode,
            Entrance = dto.Entrance,
            Floor = dto.Floor,
            IntercomCode = dto.IntercomCode,
            DeliveryInstructions = dto.DeliveryInstructions,
            IsDefault = dto.IsDefault,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.CustomerAddresses.AddAsync(address);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(address);
    }

    public async Task<CustomerAddressDto> UpdateAsync(int id, CreateCustomerAddressDto dto)
    {
        var address = await _unitOfWork.CustomerAddresses.GetByIdAsync(id);
        if (address == null) throw new NotFoundException("Address not found");

        if (dto.IsDefault && !address.IsDefault)
        {
            var existing = await _unitOfWork.CustomerAddresses.GetDefaultAsync(address.CustomerId);
            if (existing != null)
            {
                existing.IsDefault = false;
                _unitOfWork.CustomerAddresses.Update(existing);
            }
        }

        address.Type = dto.Type;
        address.RecipientName = dto.RecipientName;
        address.PhoneNumber = dto.PhoneNumber;
        address.Email = dto.Email;
        address.Country = dto.Country;
        address.City = dto.City;
        address.Street = dto.Street;
        address.Building = dto.Building;
        address.Apartment = dto.Apartment;
        address.PostalCode = dto.PostalCode;
        address.Entrance = dto.Entrance;
        address.Floor = dto.Floor;
        address.IntercomCode = dto.IntercomCode;
        address.DeliveryInstructions = dto.DeliveryInstructions;
        address.IsDefault = dto.IsDefault;
        address.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.CustomerAddresses.Update(address);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(address);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var address = await _unitOfWork.CustomerAddresses.GetByIdAsync(id);
        if (address == null) return false;

        address.IsActive = false;
        _unitOfWork.CustomerAddresses.Update(address);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SetDefaultAsync(int customerId, int addressId)
    {
        var current = await _unitOfWork.CustomerAddresses.GetDefaultAsync(customerId);
        if (current != null)
        {
            current.IsDefault = false;
            _unitOfWork.CustomerAddresses.Update(current);
        }

        var target = await _unitOfWork.CustomerAddresses.GetByIdAsync(addressId);
        if (target == null || target.CustomerId != customerId) return false;

        target.IsDefault = true;
        _unitOfWork.CustomerAddresses.Update(target);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static CustomerAddressDto MapToDto(Core.Entities.CustomerAddress a) => new()
    {
        Id = a.Id,
        RecipientName = a.RecipientName,
        PhoneNumber = a.PhoneNumber,
        Email = a.Email,
        Country = a.Country,
        City = a.City,
        Street = a.Street,
        Building = a.Building,
        Apartment = a.Apartment,
        PostalCode = a.PostalCode,
        Entrance = a.Entrance,
        Floor = a.Floor,
        IntercomCode = a.IntercomCode,
        DeliveryInstructions = a.DeliveryInstructions,
        IsDefault = a.IsDefault
    };
}
