
using HotelBooking.Application.DTOs.Hotels;
using HotelBooking.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace HotelBooking.API.Controllers;
[ApiController]
[Route("api/hotels")]
public class HotelController : ControllerBase {
    
    private readonly IHotelService _hotelservice;

    public HotelController(IHotelService hotelservice){
        _hotelservice = hotelservice;
    }

    [HttpPost]
    public async Task<ActionResult<HotelResponseDto>> CreateHotel([FromBody] CreateHotelDto request){
        var hotel = await _hotelservice.CreateHotelAsync(request);
        return Created(
            $"/api/hotels/{hotel.Id}",
            hotel
        );
    }

    [HttpGet]
    public async Task<ActionResult<List<HotelResponseDto>>> GetAllHotels(){
        var hotels = await _hotelservice.GetAllHotelsAsync();
        return Ok(hotels);
    }

    [HttpGet("{Id:guid}")]
    public async Task<ActionResult<HotelResponseDto?>> GetHotelById(Guid Id){
        var hotel = await _hotelservice.GetHotelById(Id);
        if (hotel == null){
            return NotFound();

        }     
        return Ok(hotel);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateHotelById(Guid id, [FromBody] UpdateHotelDto request){
       var hotel = await  _hotelservice.UpdateHotelById(id, request);

       if(!hotel ){
        return NotFound();
       }

       return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async  Task<ActionResult> DeleteHotelById(Guid id){
        var hotel = await _hotelservice.DeleteHotelById(id);
        if(!hotel){
            return NotFound();
        }
        return NoContent();
    }


}