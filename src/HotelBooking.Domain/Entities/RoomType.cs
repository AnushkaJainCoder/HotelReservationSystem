namespace HotelBooking.Domain.Entities;

public class RoomType{
    public Guid Id {get; set;}
    public Guid HotelId {get; set;}
    public Hotel Hotel {get; set;} = null!;
    public string RoomTypeName {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
   
   // this will change occasionally so keeping it comment for now.
       // public decimal Cost {get; set;};
   
    public int MaxOccupancy {get; set;}
    public ICollection<Reservation> Reservations {get; set;} = new List<Reservation>();
    public ICollection<Room> Rooms {get; set;} = new List<Room>(); 
}