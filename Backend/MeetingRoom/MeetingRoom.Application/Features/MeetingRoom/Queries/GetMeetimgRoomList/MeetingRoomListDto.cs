using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList
{
    public class MeetingRoomListDto
    {
        public Guid Id { get; set; }

        public required string Name { get; set; }

        public int Capacity { get; set; }

    }
}
