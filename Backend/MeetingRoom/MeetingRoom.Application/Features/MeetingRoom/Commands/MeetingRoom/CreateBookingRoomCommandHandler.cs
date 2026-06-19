using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Entities;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class CreateBookingRoomCommandHandler
    : IRequestHandler<CreateBookingRoomCommand, Guid>
    {
        private readonly IBookingRoomsRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public CreateBookingRoomCommandHandler(
            IBookingRoomsRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateBookingRoomCommand command)
        {
            var room = new BookingRooms(
                command.Name,
                command.Capacity);

            try
            {
                var result = await repository.Add(room);

                await unitOfWork.Commit();

                return result!.Id;
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}