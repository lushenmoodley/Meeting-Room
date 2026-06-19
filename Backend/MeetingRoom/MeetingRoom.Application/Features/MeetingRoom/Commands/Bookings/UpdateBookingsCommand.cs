using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class UpdateBookingsCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public Guid MeetingRoomId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public BookingStatus BookingStatus { get; set; }
    }
}
