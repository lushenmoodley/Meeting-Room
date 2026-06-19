using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Test.Application.Features.Bookings
{
    public class GetBookingDetailQueryHandler : IRequestHandler<BookingDetailQuery, BookingDetailDTO>
    {
        private readonly IBookingRepository repository;
        public GetBookingDetailQueryHandler(
            IBookingRepository repository)
        {
            this.repository = repository;
        }

        public async Task<BookingDetailDTO> Handle(
         BookingDetailQuery request)
        {
            var booking = await repository.GetById(request.Id);

            if (booking is null)
            {
                throw new NotFoundException();
            }

            return booking.ToDto();
        }

    }
}
