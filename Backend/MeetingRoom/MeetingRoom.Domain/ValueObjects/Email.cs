using MeetingRoom.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Domain.ValueObjects
{
    public class Email
    {

        public string Value { get; } = null!;

        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new BusinessRuleException($"The {nameof(email)} is required");
            }

            if (!email.Contains("@"))
            {
                throw new BusinessRuleException($"The {nameof(email)} is not valid");
            }

            Value = email;
        }
    }
}
