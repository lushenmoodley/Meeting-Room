using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class DeleteBookingCommand : IRequest<bool>
    {
        public required Guid Id { get; set; }
    }
}
