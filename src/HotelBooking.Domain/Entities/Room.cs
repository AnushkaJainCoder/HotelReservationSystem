namespace HotelBooking.Domain.Entities;

public class Room{
    public Guid ID {get; set;}
    public Guid RoomTypeId {get; set;}
    public RoomType RoomType {get; set;} = null!;
    public string RoomNumber {get; set;} = string.Empty;
}