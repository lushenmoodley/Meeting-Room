namespace MeetingRoom.API.Dtos.Booking
{
    public class CreateBookingDto
    {
        public Guid MeetingRoomId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

    }
}
