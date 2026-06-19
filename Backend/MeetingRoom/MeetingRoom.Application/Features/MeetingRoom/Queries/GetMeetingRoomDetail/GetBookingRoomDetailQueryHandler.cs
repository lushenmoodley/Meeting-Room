using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Utilities;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail
{
    public class GetBookingRoomDetailQueryHandler
        : IRequestHandler<GetBookingDetailsQuery, BookingRoomDto>
    {
        private readonly IBookingRoomsRepository repository;

        public GetBookingRoomDetailQueryHandler(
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