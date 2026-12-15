namespace HotelBooking.Domain.Entities;

public class RoomInventory{
    public Guid Id {get; set;}
    public string RoomType {get; set;} = string.Empty;
    public string Availabe {get; set;} = string.Empty;
}