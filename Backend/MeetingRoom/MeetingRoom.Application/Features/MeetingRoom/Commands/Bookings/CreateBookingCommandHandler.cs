using FluentValidation;
using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class CreateBookingCommandHandler:IRequestHandler<CreateBookingCommand,Guid>
    {

        private readonly IBookingRepository repository;
        private readonly IUnitOfWork unitOfWork;

        public CreateBookingCommandHandler(IBookingRepository repository,IUnitOfWork unitofWork)
        {
            this.repository = repository;
            this.unitOfWork = unitofWork;
        }
        public async Task<Guid> Handle(CreateBookingCommand command)
        {
            var booking = new Booking(
                command.MeetingRoomId,
                command.Title,
                command.StartTime,
                command.EndTime);

            try
            {
                var result = await repository.Add(booking);

                await unitOfWork.Commit();

                return result.Id;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    
    }
}
