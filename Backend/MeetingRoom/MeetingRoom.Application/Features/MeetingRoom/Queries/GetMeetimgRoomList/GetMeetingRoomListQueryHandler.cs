using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList
{
    public class GetMeetingRoomListQueryHandler : IRequestHandler<GetMeetingRoomListQuery, List<MeetingRoomListDto>>
    {
        private readonly IBookingRoomsRepository repository;

        public GetMeetingRoomListQueryHandler(IBookingRoomsRepository repository)
        {
            this.repository = repository;    
        }

        public async Task<List<MeetingRoomListDto>> Handle(GetMeetingRoomListQuery request)
        {
            var bookRooms = await repository.GetAll();
            var bookingRoomsDTO = bookRooms.Select(bookRooms=> bookRooms.ToDTO()).ToList();
            return bookingRoomsDTO;
        }
    }
}
