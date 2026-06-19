using FluentValidation;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class CreateBookingRoomCommandValidator:AbstractValidator<CreateBookingCommand>
    {
        public CreateBookingRoomCommandValidator() 
        {
            RuleFor(p => p.Title).NotEmpty().WithMessage("The Field {PropertyName} is required");
        }
    }
}
