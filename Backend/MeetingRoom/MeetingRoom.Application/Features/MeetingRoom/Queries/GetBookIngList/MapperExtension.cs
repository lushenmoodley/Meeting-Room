using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList
{
    public static class MapperExtension
    {
        public static BookingDetailsListDto ToDTO(this Booking booking)
        {
            var dto = new BookingDetailsListDto
            {
                Id = booking.Id,
                Title = booking.Title,
                StartTime= booking.StartTime,
                EndTime= booking.EndTime,
                IsCancelled= booking.IsCancelled,
            };

            return dto;
        }
    }
}
