using KVINT.Core.DTOs.PaymentMethod;
using KVINT.Core.Exceptions;
using KVINT.Services.Auth;

namespace KVINT.Services.PaymentMethod;

public class PaymentMethodService : IPaymentMethodService
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentMethodService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PaymentMethodDto>> GetAllAsync(bool activeOnly = true)
    {
        var methods = activeOnly
            ? await _unitOfWork.PaymentMethods.GetActiveAsync()
            : await _unitOfWork.PaymentMethods.GetAllAsync();
        return methods.Select(MapToDto);
    }

    public async Task<PaymentMethodDto?> GetByIdAsync(int id)
    {
        var method = await _unitOfWork.PaymentMethods.GetByIdAsync(id);
        return method == null ? null : MapToDto(method);
    }

    public async Task<PaymentMethodDto> CreateAsync(CreatePaymentMethodDto dto)
    {
        var method = new Core.Entities.PaymentMethod
        {
            Name = dto.Name,
            Description = dto.Description,
            LogoUrl = dto.LogoUrl,
            DisplayOrder = dto.DisplayOrder,
            IsActive = true
        };

        await _unitOfWork.PaymentMethods.AddAsync(method);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(method);
    }

    public async Task<PaymentMethodDto> UpdateAsync(int id, CreatePaymentMethodDto dto)
    {
        var method = await _unitOfWork.PaymentMethods.GetByIdAsync(id);
        if (method == null) throw new NotFoundException("Payment method not found");

        method.Name = dto.Name;
        method.Description = dto.Description;
        method.LogoUrl = dto.LogoUrl;
        method.DisplayOrder = dto.DisplayOrder;

        _unitOfWork.PaymentMethods.Update(method);
        await _unitOfWork.SaveChangesAsync();
        return MapToDto(method);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var method = await _unitOfWork.PaymentMethods.GetByIdAsync(id);
        if (method == null) return false;

        _unitOfWork.PaymentMethods.Remove(method);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleActiveAsync(int id)
    {
        var method = await _unitOfWork.PaymentMethods.GetByIdAsync(id);
        if (method == null) return false;

        method.IsActive = !method.IsActive;
        _unitOfWork.PaymentMethods.Update(method);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static PaymentMethodDto MapToDto(Core.Entities.PaymentMethod m) => new()
    {
        Id = m.Id,
        Name = m.Name,
        Description = m.Description,
        LogoUrl = m.LogoUrl,
        IsActive = m.IsActive,
        DisplayOrder = m.DisplayOrder
    };
}
