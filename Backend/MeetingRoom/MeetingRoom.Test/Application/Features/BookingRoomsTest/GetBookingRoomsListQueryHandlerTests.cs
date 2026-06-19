using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Domain.Entities;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using NSubstitute;
namespace MeetingRoom.Test.Application.Features.BookingRoomsTest
{
    [TestClass]
    public class GetBookingRoomsListQueryHandlerTests
    {
        private IBookingRoomsRepository repository;
        private GetMeetingRoomListQueryHandler handler;

        [TestInitialize]
        public async Task Handle_WhenThereAreBookingRooms_ReturnListOfThem()
        {
            var bookingRooms = new List<BookingRooms>
            {
                new BookingRooms(Guid.NewGuid(), "Board Room", 10),
                new BookingRooms(Guid.NewGuid(), "Training Room", 20)
            };

            repository.GetAll().Returns(bookingRooms);

            var expected = bookingRooms.Select(d=> new MeetingRoomListDto
            {
                Id=d.Id,
                Name=d.Name,
                Capacity=d.Capacity
            }).ToList();

            var result = await handler.Handle(new GetMeetingRoomListQuery());

            Assert.AreEqual(expected.Count, result.Count);

            for(int i=0;i<expected.Count;i++)
            {
                Assert.AreEqual(expected[i].Id, result[i].Id);
                Assert.AreEqual(expected[i].Name, result[i].Name);
                Assert.AreEqual(expected[i].Capacity, result[i].Capacity);
            }

        }

    }
}
