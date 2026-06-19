using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail
{
    public static class MapperExtensions
    {
        public static BookingRoomDto ToDto(this BookingRooms bookingRoom)
        {
            return new BookingRoomDto
            {
                Id = bookingRoom.Id,
                Name=bookingRoom.Name,
                Capacity=bookingRoom.Capacity   

            };
        }
    }
}
