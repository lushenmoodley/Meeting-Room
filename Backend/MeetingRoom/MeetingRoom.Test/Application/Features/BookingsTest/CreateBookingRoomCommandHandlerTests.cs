using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings;
using MeetingRoom.Domain.Entities;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace MeetingRoom.Test.Application.Features.Bookings
{
    [TestClass]
    public class CreateBookingRoomCommandHandlerTests
    {
        private IBookingRepository repository = null!;
        private IUnitOfWork unitOfWork = null!;
        private CreateBookingCommandHandler handler = null!;

        [TestInitialize]
        public void Setup()
        {
            repository = Substitute.For<IBookingRepository>();
            unitOfWork = Substitute.For<IUnitOfWork>();

            handler = new CreateBookingCommandHandler(
                repository,
                unitOfWork);
        }

        [TestMethod]
        public async Task Handle_ValidCommand_ReturnsBookingId()
        {
            var command = new CreateBookingCommand
            {
                MeetingRoomId = Guid.NewGuid(),
                Title = "Team Standup",
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };

            var booking = new Booking(
                command.MeetingRoomId,
                command.Title,
                command.StartTime,
                command.EndTime);

            repository.Add(Arg.Any<Booking>())
                      .Returns(booking);

            var result = await handler.Handle(command);

            await repository.Received(1)
                            .Add(Arg.Any<Booking>());

            await unitOfWork.Received(1).Commit();

            Assert.AreEqual(booking.Id, result);
        }

        [TestMethod]
        public async Task Handle_WhenErrorOccurs_RollsBack()
        {
            var command = new CreateBookingCommand
            {
                MeetingRoomId = Guid.NewGuid(),
                Title = "Team Standup",
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1)
            };

            repository.Add(Arg.Any<Booking>())
                      .Throws<Exception>();

            await Assert.ThrowsExceptionAsync<Exception>(
                async () => await handler.Handle(command));

            await unitOfWork.Received(1).Rollback();
        }
    }
}