using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class DeleteBookingCommandHandler
        : IRequestHandler<DeleteBookingCommand, bool>
    {
        private readonly IBookingRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteBookingCommandHandler(
            IBookingRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteBookingCommand request)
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
