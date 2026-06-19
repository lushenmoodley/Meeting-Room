using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList
{
    public class GetBookingListQueryHandler : IRequestHandler<GetBookingListQuery, List<BookingDetailsListDto>>
    {
        private readonly IBookingRepository repository;

        public GetBookingListQueryHandler(IBookingRepository repository)
        {
            this.repository = repository;
        }

        public async Task<List<BookingDetailsListDto>> Handle(GetBookingListQuery request)
        {
            var bookings = await repository.GetAll();
            var bookingDTO = bookings.Select(bookings => bookings.ToDTO()).ToList();
            return bookingDTO;
        }
    }
}
