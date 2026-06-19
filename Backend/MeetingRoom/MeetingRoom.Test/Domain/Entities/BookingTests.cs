using MeetingRoom.Domain.Entities;
using MeetingRoom.Domain.Exceptions;

namespace MeetingRoom.Test.Domain.Entities
{
    [TestClass]
    public class BookingTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_NullTitle_Throws()
        {
            new Booking(
                Guid.NewGuid(),
                null!,
                DateTime.UtcNow.AddHours(1),
                DateTime.UtcNow.AddHours(2));
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_EmptyTitle_Throws()
        {
            new Booking(
                Guid.NewGuid(),
                "",
                DateTime.UtcNow.AddHours(1),
                DateTime.UtcNow.AddHours(2));
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_StartTimeAfterEndTime_Throws()
        {
            new Booking(
                Guid.NewGuid(),
                "Team Meeting",
                DateTime.UtcNow.AddHours(2),
                DateTime.UtcNow.AddHours(1));
        }

        [TestMethod]
        public void Constructor_ValidBooking_CreatesBooking()
        {
            var booking = new Booking(
                Guid.NewGuid(),
                "Team Meeting",
                DateTime.UtcNow.AddHours(1),
                DateTime.UtcNow.AddHours(2));

            Assert.AreEqual("Team Meeting", booking.Title);
            Assert.IsFalse(booking.IsCancelled);
            Assert.AreNotEqual(Guid.Empty, booking.Id);
        }

        [TestMethod]
        public void Cancel_SetsIsCancelledToTrue()
        {
            var booking = new Booking(
                Guid.NewGuid(),
                "Team Meeting",
                DateTime.UtcNow.AddHours(1),
                DateTime.UtcNow.AddHours(2));

            booking.Cancel();

            Assert.IsTrue(booking.IsCancelled);
        }
    }
}