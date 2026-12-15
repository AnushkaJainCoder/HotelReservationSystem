using System.ComponentModel.DataAnnotations;
namespace HotelBooking.Application.DTOs.Hotels;

public class CreateHotelDto
{

    [Required]
    [MaxLength(150)]
    public string Name {get; set;} = string.Empty;
   
    [Required]
    [MaxLength(250)]
    public string Address {get; set;} = string.Empty;
  
    [Required]
    [MaxLength(100)]
    public string City {get; set;} = string.Empty;
   
    [MaxLength(1500)]
    public string Description {get; set;} = string.Empty;
}