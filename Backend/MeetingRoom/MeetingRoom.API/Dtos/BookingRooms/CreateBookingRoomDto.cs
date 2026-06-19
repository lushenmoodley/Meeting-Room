namespace MeetingRoom.API.Dtos.BookingRooms
{
    public class CreateBookingRoomDto
    {
        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }
    }
}
