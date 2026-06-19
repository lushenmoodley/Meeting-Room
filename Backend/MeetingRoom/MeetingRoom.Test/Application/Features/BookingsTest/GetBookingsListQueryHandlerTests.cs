using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Domain.Entities;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Test.Application.Features.BookingsTest
{
    [TestClass]
    public class GetBookingsListQueryHandlerTests
    {
        private readonly IBookingRepository repository;
        private GetBookingListQueryHandler handler;

        [TestInitialize]
        public async Task Handle_WhenThereAreBookingRooms_ReturnListOfThem()
        {
            var bookings = new List<Booking>
            {
                    new Booking(
                    Guid.NewGuid(),
                    "Board Room Meeting",
                    DateTime.Now,
                    DateTime.Now.AddHours(1))
            };

            repository.GetAll().Returns(bookings);

            var expected = bookings.Select(d => new BookingDetailsListDto
            {
                Id = d.Id,
                Title = d.Title,
                StartTime = d.StartTime,
                EndTime = d.EndTime
            }).ToList();

            var result = await handler.Handle(new GetBookingListQuery());

            Assert.AreEqual(expected.Count, result.Count);

            for (int i = 0; i < expected.Count; i++)
            {
                Assert.AreEqual(expected[i].Id, result[i].Id);
                Assert.AreEqual(expected[i].Title, result[i].Title);
                Assert.AreEqual(expected[i].StartTime, result[i].StartTime);
                Assert.AreEqual(expected[i].EndTime, result[i].EndTime);
            }
        }

    }
}
