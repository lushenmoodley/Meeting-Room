using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail
{
    public class GetBookingDetailsQuery:IRequest<BookingRoomDto>
    {
        public required Guid Id { get; set; }




    }
}
