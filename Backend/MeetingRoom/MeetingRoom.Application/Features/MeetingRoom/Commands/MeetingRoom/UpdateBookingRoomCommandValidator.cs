using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom
{
    public class UpdateBookingRoomCommandValidator:AbstractValidator<UpdateBookingRoomCommand>
    {
        public UpdateBookingRoomCommandValidator()
        {
            RuleFor(p => p.Name).NotEmpty().WithMessage("The field {PropertyName} is required");
        }

    }
}
