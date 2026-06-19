using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail
{
    public static class MapperExtensions
    {
        public static BookingDetailDTO ToDto(this Booking Booking)
        {
            return new BookingDetailDTO
            {
               Id=Booking.Id,
               MeetingRoomId=Booking.MeetingRoomId,
               Title=Booking.Title,
               StartTime = Booking.StartTime,
               EndTime = Booking.EndTime,
               IsCancelled = Booking.IsCancelled,
         
            };
        }
    }
}
