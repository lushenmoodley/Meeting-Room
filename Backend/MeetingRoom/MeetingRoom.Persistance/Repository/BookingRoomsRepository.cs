using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Domain.Entities;

namespace MeetingRoom.Persistance.Repository
{
    public class BookingRoomsRepository
        : Repository<BookingRooms>, IBookingRoomsRepository
    {
        public BookingRoomsRepository(
            MeetingRoomDBContext context)
            : base(context)
        {
        }
    }
}