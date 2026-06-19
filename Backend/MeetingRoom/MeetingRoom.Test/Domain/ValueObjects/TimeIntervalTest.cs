using MeetingRoom.Domain.Exceptions;
using MeetingRoom.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Test.Domain.ValueObjects
{
    [TestClass]
    public class TimeIntervalTest
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_StartIsAfterEnd_Throws()
        {
            new TimeInterval(DateTime.UtcNow,DateTime.UtcNow.AddDays(-1));
        }

        [TestMethod]
        public void Constructor_ValidTimeInterval_Throws()
        {
            new TimeInterval(DateTime.UtcNow, DateTime.UtcNow.AddDays(1));
        }

    }
}
