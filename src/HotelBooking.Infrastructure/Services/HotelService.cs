using HotelBooking.Application.Interfaces;
namespace HotelBooking.Infrastructure.Services;

public class HotelService: IHotelService{

    private readonly HotelBookingDbContext _context;

    public HotelService(HotelBookingDbContext context){
        _context = context;
    }

    public async Task<HotelResponseDto> CreateHotelAsync(CreateHotelDto request){
        var hotel = new Hotel{
            ID = Guid.NewGuid(),
            Name = request.name,
            Address = request.Address,
            City = request.City,
            Description = request.Description
        };
    
    _context.Hotels.Add(hotel);
    await _context.SaveChangesAsync();

    return new HotelResponseDto{
        Id = hotel.Id,
        Name = hotel.name,
        Address = hotel.Address,
        City = hotel.City,
        Description = hotel.Description,
    };
    }
}