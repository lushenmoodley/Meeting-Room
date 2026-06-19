using FluentValidation;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings
{
    public class UpdateBookingCommandValidator : AbstractValidator<UpdateBookingsCommand>
    {
        public UpdateBookingCommandValidator()
        {
            RuleFor(p => p.Title).NotEmpty().WithMessage("The field {PropertyName} is required");
        }
    }
}
