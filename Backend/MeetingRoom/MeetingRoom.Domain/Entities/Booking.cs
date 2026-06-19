using MeetingRoom.Domain.Enums;
using MeetingRoom.Domain.Exceptions;
using MeetingRoom.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MeetingRoom.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; private set; }

        public Guid MeetingRoomId { get; private set; }

        public string Title { get; private set; } = null!;

        public DateTime StartTime { get; private set; }

        public DateTime EndTime { get; private set; }

        public bool IsCancelled { get; private set; }

        public BookingRooms? MeetingRoom { get; private set; }

        public BookingStatus BookingStatus { get; private set; }

        protected Booking() { }

        public Booking(
            Guid meetingRoomId,
            string title,
            DateTime startTime,
            DateTime endTime)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new BusinessRuleException("Booking title is required");

            if (startTime >= endTime)
                throw new BusinessRuleException(
                    "Start time must be before end time");

            Id = Guid.CreateVersion7();
            MeetingRoomId = meetingRoomId;
            Title = title;
            StartTime = startTime;
            EndTime = endTime;
            IsCancelled = false;
        }

        public void Update(
            Guid roomId,
            string title,
            DateTime startTime,
            DateTime endTime,
            BookingStatus bookingStatus)
        {
            if (startTime >= endTime)
                throw new BusinessRuleException(
                    "Start time must be before end time");
    
            MeetingRoomId = roomId;
            Title = title;
            StartTime = startTime;
            EndTime = endTime;
            BookingStatus = (BookingStatus)bookingStatus;
        }

        public void Cancel()
        {
            IsCancelled = true;
        }




    }
}
