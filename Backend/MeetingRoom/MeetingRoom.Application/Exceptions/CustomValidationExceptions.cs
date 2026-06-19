using FluentValidation.Results;
using System;
using System.Collections.Generic;

using System.Text;

namespace MeetingRoom.Application.Exceptions
{
    public class CustomValidationExceptions:Exception
    {

        public List<string> ValidationErrors { get; set; } = [];

        public CustomValidationExceptions(ValidationResult validationResult)
        {
            foreach(var validationError in validationResult.Errors)
            {
                ValidationErrors.Add(validationError.ErrorMessage);
            }
        }
    }
}
