using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail
{
    public class GetBookingDetailQueryHandler
        : IRequestHandler<BookingDetailQuery, BookingDetailDTO>
    {
        private readonly IBookingRepository repository;

        public GetBookingDetailQueryHandler(
            IBookingRepository repository)
        {
            this.repository = repository;
        }

        public async Task<BookingDetailDTO> Handle(BookingDetailQuery request)
        {
            var booking = await repository.GetById(request.Id);

            if (booking is null)
            {
                throw new NotFoundException();
            }           

            return new BookingDetailDTO
            {
               Id= booking.Id,
               Title= booking.Title,
               MeetingRoomId=booking.MeetingRoomId,
               StartTime= booking.StartTime,
               EndTime= booking.EndTime,
               IsCancelled= booking.IsCancelled,
               BookingStatus = Enum.GetName(typeof(BookingStatus), booking.BookingStatus)
            };
        }
    }
}
