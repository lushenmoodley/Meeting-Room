using FluentValidation;
using MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class CreateBookingCommandValidator:AbstractValidator<CreateBookingCommand>
    {
        public CreateBookingCommandValidator() 
        {
            RuleFor(p => p.Title).NotEmpty().WithMessage("The Field {PropertyName} is required");
        }
    }
}
