using KVINT.Core.DTOs.StoreLocation;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.StoreLocation;

public class StoreLocationService : IStoreLocationService
{
    private readonly IUnitOfWork _unitOfWork;

    public StoreLocationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<StoreLocationDto>> GetAllAsync(bool activeOnly = true)
    {
        var locations = activeOnly
            ? await _unitOfWork.StoreLocations.GetActiveAsync()
            : await _unitOfWork.StoreLocations.GetAllAsync();
        return locations.Select(MapToDto);
    }

    public async Task<StoreLocationDto?> GetByIdAsync(int id)
    {
        var location = await _unitOfWork.StoreLocations.GetByIdAsync(id);
        return location == null ? null : MapToDto(location);
    }

    public async Task<StoreLocationDto> CreateAsync(CreateStoreLocationDto dto)
    {
        var location = new Core.Entities.StoreLocation
        {
            Name = dto.Name,
            Description = dto.Description,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            WorkingHours = dto.WorkingHours,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            ImageUrl = dto.ImageUrl,
            HasParking = dto.HasParking,
            HasWheelchairAccess = dto.HasWheelchairAccess,
            DisplayOrder = dto.DisplayOrder,
            IsActive = true
        };

        await _unitOfWork.StoreLocations.AddAsync(location);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(location);
    }

    public async Task<StoreLocationDto> UpdateAsync(int id, CreateStoreLocationDto dto)
    {
        var location = await _unitOfWork.StoreLocations.GetByIdAsync(id);
        if (location == null) throw new NotFoundException("Store location not found");

        location.Name = dto.Name;
        location.Description = dto.Description;
        location.Address = dto.Address;
        location.City = dto.City;
        location.Country = dto.Country;
        location.PhoneNumber = dto.PhoneNumber;
        location.Email = dto.Email;
        location.WorkingHours = dto.WorkingHours;
        location.Latitude = dto.Latitude;
        location.Longitude = dto.Longitude;
        location.ImageUrl = dto.ImageUrl;
        location.HasParking = dto.HasParking;
        location.HasWheelchairAccess = dto.HasWheelchairAccess;
        location.DisplayOrder = dto.DisplayOrder;

        _unitOfWork.StoreLocations.Update(location);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(location);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await _unitOfWork.StoreLocations.GetByIdAsync(id);
        if (location == null) return false;

        _unitOfWork.StoreLocations.Remove(location);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var location = await _unitOfWork.StoreLocations.GetByIdAsync(id);
        if (location == null) return false;

        location.IsActive = !location.IsActive;
        _unitOfWork.StoreLocations.Update(location);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static StoreLocationDto MapToDto(Core.Entities.StoreLocation s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Description = s.Description,
        Address = s.Address,
        City = s.City,
        Country = s.Country,
        PhoneNumber = s.PhoneNumber,
        Email = s.Email,
        WorkingHours = s.WorkingHours,
        Latitude = s.Latitude,
        Longitude = s.Longitude,
        ImageUrl = s.ImageUrl,
        HasParking = s.HasParking,
        HasWheelchairAccess = s.HasWheelchairAccess,
        IsActive = s.IsActive,
        DisplayOrder = s.DisplayOrder
    };
}
