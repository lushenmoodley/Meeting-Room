using FluentValidation;
using MeetingRoom.Application.Exceptions;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Entities;
using MeetingRoom.Domain.Exceptions;
using Microsoft.Testing.Platform.Requests;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Test.Application.Utilities.Mediator
{
    public class SimpleMediatorTest
    {
        public class FalseRequest : IRequest<string> 
        {
            public required string Name { get; set; }        
        }

        public class FalseRequestValidator:AbstractValidator<FalseRequest>
        {
            public FalseRequestValidator()
            {
                RuleFor(x => x.Name).NotEmpty();
            }
        }

        [TestMethod]
        public async Task Send_WithRegisteredHandler_HandleIsExecuted()
        {
            var request = new FalseRequest() { Name = "Example" }
;
            var handlerMock = Substitute.For<IRequestHandler<FalseRequest, string>>();

            var serviceProvider=Substitute.For<IServiceProvider>();

            serviceProvider.GetService(typeof(IRequestHandler<FalseRequest, string>)).Returns(handlerMock);

            var mediator = new SimpleMediator(serviceProvider);

            var result=await mediator.Send(request);

            await handlerMock.Received(1).Handle(request);

        }

        [TestMethod]
        [ExpectedException(typeof(MediatorException))]
        public async Task Send_WithRegisteredHandler_Throws()
        {
            var request = new FalseRequest() { Name = "Example" };
            var serviceProvider = Substitute.For<IServiceProvider>();
            serviceProvider.GetService(typeof(IRequestHandler<FalseRequest, string>)).ReturnsNull();

        }

        [TestMethod]
        [ExpectedException(typeof(CustomValidationExceptions))]
        public async Task Send_InvalidCommand_Throws()
        {
            var request = new FalseRequest() { Name = "Example" };
            var serviceProvider = Substitute.For<IServiceProvider>();
            var validator = new FalseRequestValidator();
            serviceProvider.GetService(typeof(IRequestHandler<FalseRequest, string>)).ReturnsNull();

            var mediator = new SimpleMediator(serviceProvider);

            await mediator.Send(request);

        }
    }
}
