using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class CreateBookingCommand:IRequest<Guid>
    {
        public Guid MeetingRoomId { get; set; }

        public required string Title { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }


    }
}
