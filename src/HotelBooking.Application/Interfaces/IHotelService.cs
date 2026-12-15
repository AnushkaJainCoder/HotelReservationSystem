using HotelBooking.Application.DTOs.Hotels;
namespace HotelBooking.Application.Interfaces;

public interface IHotelService {

    Task<HotelResponseDto> CreateHotelAsync(
        CreateHotelDto request);
}