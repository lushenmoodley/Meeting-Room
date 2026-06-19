using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList
{
    public class BookingDetailsListDto
    {
        public Guid Id { get; set; }

        public Guid MeetingRoomId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public Boolean IsCancelled { get; set; }

        public int BookingStatus { get; set; }
    }
}
