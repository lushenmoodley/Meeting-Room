using MeetingRoom.Domain.Exceptions;
using MeetingRoom.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MeetingRoom.Test.Domain.ValueObjects
{
    [TestClass]
    public class EmailTest
    {
        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_NullEmail_Throws()
        {
            new Email(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(BusinessRuleException))]
        public void Constructor_EmailWithoutAt_Throws()
        {
            new Email("lushen.com");
        }

        [TestMethod]
        public void Constructor_ValidEmail_Throws()
        {
            new Email("lushenmoodley@yahoo.com.com");
        }

    }
}
