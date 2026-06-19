using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList
{
    public static class MapperExtensions
    {
        public static MeetingRoomListDto ToDTO (this BookingRooms bookingRoom)
        {
            var dto=new MeetingRoomListDto 
            {
                Id = bookingRoom.Id,
                Name=bookingRoom.Name,
                Capacity=bookingRoom.Capacity
            };

            return dto;
        }
    }
}
