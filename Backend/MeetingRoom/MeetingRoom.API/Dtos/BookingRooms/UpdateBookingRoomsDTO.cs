using System.ComponentModel.DataAnnotations;

namespace MeetingRoom.API.Dtos.BookingRooms
{
    public class UpdateBookingRoomsDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;
 
        public int Capacity { get; set; }
    }
}
