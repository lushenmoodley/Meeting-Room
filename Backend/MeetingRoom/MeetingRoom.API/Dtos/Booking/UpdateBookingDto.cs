namespace MeetingRoom.API.Dtos.Booking
{
    public class UpdateBookingDto
    {
        public Guid MeetingRoomId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int BookingStatus { get; set; }
    }
}
