using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Utilities;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class DeleteBookingRoomCommandHandler
        : IRequestHandler<DeleteBookingRoomCommand, bool>
    {
        private readonly IBookingRoomsRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteBookingRoomCommandHandler(
            IBookingRoomsRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteBookingRoomCommand request)
        {
            var bookingRoom = await repository.GetById(request.Id);

            if (bookingRoom is null)
            {
                throw new NotFoundException();
            }

            try
            {
                await repository.Delete(bookingRoom);
                await unitOfWork.Commit();

                return true;
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}