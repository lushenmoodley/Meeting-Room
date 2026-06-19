using MeetingRoom.Application.Utilities;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class CreateBookingRoomCommand : IRequest<Guid>
    {
        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }
    }
}