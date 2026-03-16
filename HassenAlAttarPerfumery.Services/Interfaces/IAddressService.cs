using HassenAlAttarPerfumery.Shared.OrderDtos;

namespace HassenAlAttarPerfumery.Services.Interfaces
{
    public interface IAddressService
    {
        Task<IReadOnlyList<AddressDto>> GetUserAddressesAsync(int userId);
        Task<AddressDto?> GetAddressByIdAsync(int addressId, int userId, bool isAdmin);
        Task<AddressDto?> CreateAddressAsync(int userId, CreateAddressDto createAddressDto);
        Task<AddressDto?> UpdateAddressAsync(int userId, UpdateAddressDto updateAddressDto);
        Task<bool> DeleteAddressAsync(int addressId, int userId, bool isAdmin);
        Task<AddressDto?> SetDefaultAddressAsync(int addressId, int userId);
    }
}