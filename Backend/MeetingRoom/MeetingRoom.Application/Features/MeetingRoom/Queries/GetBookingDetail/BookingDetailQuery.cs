using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail
{
    public class BookingDetailQuery:IRequest<BookingDetailDTO>
    {
        public required Guid Id { get; set; }
    }
}
