using HotelBooking.Application.Interfaces;
using HotelBooking.Application.DTOs.Hotels;
using HotelBooking.Domain.Entities;
using HotelBooking.Infrastructure.Data;
namespace HotelBooking.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
public class HotelService: IHotelService{

    private readonly HotelBookingDbContext _context;

    public HotelService(HotelBookingDbContext context){
        _context = context;
    }

    public async Task<HotelResponseDto> CreateHotelAsync(CreateHotelDto request){
        var hotel = new Hotel{
            Id = Guid.NewGuid(),
            Name = request.Name,
            Address = request.Address,
            City = request.City,
            Description = request.Description
        };
    
    _context.Hotels.Add(hotel);
    await _context.SaveChangesAsync();

    return new HotelResponseDto{
        Id = hotel.Id,
        Name = hotel.Name,
        Address = hotel.Address,
        City = hotel.City,
        Description = hotel.Description,
    };
    }

    public async Task<List<HotelResponseDto>> GetAllHotelsAsync(){
        var hotels = await _context.Hotels
            .AsNoTracking()
            .OrderBy(h=>h.Name)
            .Select(h=>new HotelResponseDto{
                Id = h.Id,
                Name = h.Name,
                City = h.City,
                Address = h.Address,
                Description = h.Description
            }).ToListAsync();
        return hotels;
    }

    public async Task<HotelResponseDto?> GetHotelById(Guid Id){
        var hotel = await _context.Hotels
        .AsNoTracking()
        .Where(h=>h.Id == Id)
        .Select(h=>new HotelResponseDto{
            Id = h.Id,
            Name = h.Name,
            City = h.City,
            Address = h.Address,
                Description = h.Description
        }).FirstOrDefaultAsync();

       
        return hotel;
    }
}