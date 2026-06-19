using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Entities;
using NSubstitute;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail
{
    public class GetMeetingRoomDetailQueryHandler
        : IRequestHandler<GetBookingDetailsQuery, BookingRoomDto>
    {
        private readonly IBookingRoomsRepository repository;

        public GetMeetingRoomDetailQueryHandler(
            IBookingRoomsRepository repository)
        {
            this.repository = repository;
        }

        public async Task<BookingRoomDto> Handle(
            GetBookingDetailsQuery request)
        {
            var room = await repository.GetById(request.Id);

            if (room is null)
            {
                throw new NotFoundException();
            }

            return room.ToDto();
        }
    }
}