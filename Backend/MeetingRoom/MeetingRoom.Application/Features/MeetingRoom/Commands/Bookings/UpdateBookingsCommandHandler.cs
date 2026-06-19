using FluentValidation;
using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class UpdateBookingsCommandHandler : IRequestHandler<UpdateBookingsCommand, bool>
    {
        private readonly IBookingRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public UpdateBookingsCommandHandler(
            IBookingRepository repository,
            IUnitOfWork unitOfWork)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateBookingsCommand request)
        {
            var bookingRoom = await repository.GetById(request.Id);

            if (bookingRoom is null)
            {
                throw new NotFoundException();
            }

            bookingRoom.Update(
                request.MeetingRoomId,
                request.Title,
                request.StartTime,
                request.EndTime,
                (BookingStatus)request.BookingStatus);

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
