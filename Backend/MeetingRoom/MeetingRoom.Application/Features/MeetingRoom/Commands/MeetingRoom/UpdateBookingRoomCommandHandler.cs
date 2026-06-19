using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Utilities;
using System;
using System.Threading.Tasks;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class UpdateBookingRoomCommandHandler
        : IRequestHandler<UpdateBookingRoomCommand, bool>
    {
        private readonly IBookingRoomsRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public UpdateBookingRoomCommandHandler(
            IBookingRoomsRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateBookingRoomCommand request)
        {
            var bookingRoom = await repository.GetById(request.Id);

            if (bookingRoom is null)
            {
                throw new NotFoundException();
            }

            bookingRoom.UpdateName(request.Name,request.Capacity);

            try
            {
                await repository.Update(bookingRoom);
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