namespace HotelBooking.Domain.Entities;
using HotelBooking.Domain.Enums;

public class Reservation{
    public Guid Id {get; set;}
    public Guid GuestId {get; set;}
    public Guest Guest {get; set;} = null!;
    public Guid RoomTypeId {get; set;}
    public RoomType RoomType {get; set;} = null!;
    public DateTime CheckInDate {get; set;}
    public DateTime CheckOutDate {get; set;}
    public DateTime ReservationDate {get; set;}
    public ReservationStatus Status {get; set;} 
   
}