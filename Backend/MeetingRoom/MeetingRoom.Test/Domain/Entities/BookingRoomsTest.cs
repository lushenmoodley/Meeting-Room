using MeetingRoom.Domain.Entities;
using MeetingRoom.Domain.Exceptions;

namespace MeetingRoom.Test.Domain.Entities
{
    [TestClass]
    public class BookingRoomsTests
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_NullName_Throws()
        {
            new BookingRooms(null!, 10);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_EmptyName_Throws()
        {
            new BookingRooms("", 10);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_CapacityLessThanOrEqualToZero_Throws()
        {
            new BookingRooms("Board Room", 0);
        }

        [TestMethod]
        public void Constructor_ValidRoom_CreatesRoom()
        {
            var room = new BookingRooms("Board Room", 20);

            Assert.IsNotNull(room);
            Assert.AreEqual("Board Room", room.Name);
            Assert.AreEqual(20, room.Capacity);
            Assert.AreNotEqual(Guid.Empty, room.Id);
        }
    }
}